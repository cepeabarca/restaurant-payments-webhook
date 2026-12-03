namespace PaymentsWebhook.Application.Abstractions;

public sealed class DuplicateEntryException(Exception innerException)
    : Exception("The entry already exists.", innerException);

public sealed class ConcurrencyConflictException(Exception innerException)
    : Exception("The entry was modified by another process.", innerException);
