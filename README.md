# Restaurant Payments Webhook

## How to run it

Requirements: Docker. The .NET 11 SDK is only needed to run it outside Docker or to run the tests.

```bash
# API + PostgreSQL (migrations and example data are applied on startup)
docker compose up -d --build

# Send a payment, then check the order
curl -i -X POST http://localhost:8080/webhooks/payments \
  -H "Content-Type: application/json" -H "X-Webhook-Secret: la-esquina-2026" \
  -d '{ "eventId": "evt_001", "orderId": 1042, "amount": 200.00, "status": "approved" }'
curl http://localhost:8080/orders/1042 -H "X-Webhook-Secret: la-esquina-2026"

# Without Docker: in-memory database, same seed data, http://localhost:5080
dotnet run --project src/PaymentsWebhook.Api

# Tests: unit + e2e (in-memory) + integration (PostgreSQL in a container, needs Docker)
dotnet test

# New migration
dotnet tool restore
dotnet ef migrations add <Name> --project src/PaymentsWebhook.Infrastructure --output-dir Persistence/Migrations
```

[`requests.http`](requests.http) walks through every case: 202, duplicate, paid, overpaid, rejected, 404, 400, and 401.

Seeded example orders:

| Order | Total | Paid | Status |
|---|---|---|---|
| 1042 | 500.00 | 0.00 | Pending |
| 1043 | 200.00 | 0.00 | Pending |
| 1044 | 120.00 | 0.00 | Pending |
| 1045 | 300.00 | 100.00 | PartiallyPaid |
| 1046 | 90.00 | 90.00 | Paid |

## What I built

This is a .NET 11 webhook that receives payment events for restaurant bills. Each event is validated (401 → 400 → 404), deduplicated by `(eventId, orderId)`, and stored in a `processed_events` inbox table that works as the queue. The API answers `202 Accepted`, or `200` with `type: "duplicate"` for a repeated event. A background worker then applies approved payments through an order state machine (Pending → PartiallyPaid → Paid → Overpaid). It also marks rejected events as processed without changing the order. The code follows DDD layers (Domain / Application / Infrastructure / Api), uses EF Core migrations on PostgreSQL, and models every outcome with C# 15 native `union` types.

## Decisions

- **Asynchronous inbox instead of processing inside the request.** The webhook only validates and enqueues, so it stays fast under bursts and provider retries. Correctness comes from the composite primary key, which makes duplicates impossible, plus optimistic concurrency on the order. The cost is eventual consistency: the response cannot include the new order status, so clients follow the `Location` header to `GET /orders/{id}`.
- **In-memory database for e2e tests, real PostgreSQL for integration tests.** The e2e suite runs in seconds without Docker. But EF's in-memory provider has no transactions and no unique-constraint races. So the guarantees that matter most (exactly-once storage under 20 concurrent copies of the same event, and atomic order + event updates) are only proven by the Testcontainers suite. I also moved from .NET 10 LTS to .NET 11 STS to use native union types, which means a shorter support window.

## How I used AI

I used Claude Code (Claude Opus 5.5) in VS Code. I gave it the requirements, it asked clarifying questions first, and then it wrote the code and tests while I steered the design. Some of my prompts:

1. *"Build a webhook with .NET, an in-memory DB to mock the database, EF Core with migrations, DDD and clean code. `POST /webhooks/payments` must be idempotent for the same eventId and orderId, use a state machine Pending → PartiallyPaid → Paid / Overpaid, return 404 for an unknown order and 400 for an amount ≤ 0… ask me about anything ambiguous."*
2. *"For point 6, use option B."* (I chose a real queue with a background worker over synchronous processing.)
3. *"Use the latest .NET version, forget the LTS restriction, use the version that supports union types."*

**What the AI got wrong:** its first `GET /orders/{id}` loaded the order and its payment events in two separate queries. The e2e tests became flaky, because a read could land between the worker's update and the second query. That showed an event as processed next to the old `amountPaid`. The fix was a single-statement read model (`OrderDetailsReader`), which PostgreSQL serves from one consistent snapshot. The same investigation found a second issue: parallel test classes were starting four app hosts (and four queue workers) because `WebApplicationFactory` was started lazily from several threads. The fixture now starts the server once. The AI also first added EF Core 11 packages to a `net10.0` project, and I had to pin them.

## With more time

- Claim queue rows with `SELECT … FOR UPDATE SKIP LOCKED`, so several API replicas can share the worker without wasted retries.
- Replace the static shared secret with HMAC signature verification, a timestamp to prevent replays, and secret rotation.
- Add an admin endpoint to inspect and replay `Failed` events, plus metrics and alerts for queue depth and age.
- Support refunds and chargebacks as new `IPaymentStatusPolicy` implementations, and store a currency with each amount.
- Add a GitHub Actions pipeline that runs all three test suites and builds the Docker image.
