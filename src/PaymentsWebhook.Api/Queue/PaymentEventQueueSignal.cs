using System.Threading.Channels;
using PaymentsWebhook.Application.Abstractions;

namespace PaymentsWebhook.Api.Queue;

public sealed class PaymentEventQueueSignal : IPaymentEventEnqueuedNotifier
{
    private readonly Channel<byte> signals = Channel.CreateBounded<byte>(
        new BoundedChannelOptions(capacity: 1) { FullMode = BoundedChannelFullMode.DropWrite });

    public void NotifyEventEnqueued() => signals.Writer.TryWrite(0);

    public async Task WaitForEventOrTimeoutAsync(TimeSpan timeout, CancellationToken stoppingToken)
    {
        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        timeoutSource.CancelAfter(timeout);
        try
        {
            await signals.Reader.ReadAsync(timeoutSource.Token);
        }
        catch (OperationCanceledException) when (!stoppingToken.IsCancellationRequested)
        {
        }
    }
}
