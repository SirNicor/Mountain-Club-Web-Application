#nullable enable

using System;

namespace Domain.Exceptions;

public class BusinessException : Exception
{
    public BusinessException() : base("Нарушено бизнес-правило.") { }

    public BusinessException(string message) : base(message) { }

    public BusinessException(string message, Exception? innerException) : base(message, innerException) { }
}