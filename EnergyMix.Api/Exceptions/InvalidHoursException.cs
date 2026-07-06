namespace EnergyMix.Api.Exceptions;

public class InvalidHoursException() : Exception("Hours must be between 1 and 6.") { }