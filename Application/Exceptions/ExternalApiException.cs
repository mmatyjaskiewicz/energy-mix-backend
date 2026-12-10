namespace Application.Exceptions;

public class ExternalApiException(string message) : Exception(message) { }