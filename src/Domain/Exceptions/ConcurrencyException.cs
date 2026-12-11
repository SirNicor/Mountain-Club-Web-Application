#nullable enable

using System;

namespace Domain.Exceptions;

public class ConcurrencyException : BusinessException
{
    public ConcurrencyException() : base("Конфликт конкурентного доступа к данным.") { }

    public ConcurrencyException(string message) : base(message) { }

    public ConcurrencyException(string message, Exception? innerException) : base(message, innerException) { }
}