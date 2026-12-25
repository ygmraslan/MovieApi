namespace MovieApi.Application.Exceptions;

/// <summary>The request points to records that do not exist.</summary>
public class BadRequestException(string message) : Exception(message);
