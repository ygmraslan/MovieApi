namespace MovieApi.Application.Exceptions;

/// <summary>The operation clashes with existing data.</summary>
public class ConflictException(string message) : Exception(message);
