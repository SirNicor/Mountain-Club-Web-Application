#nullable enable

using System;

namespace Domain.Exceptions;

public class NotFoundException : BusinessException
{
    public NotFoundException() : base("Запрашиваемый ресурс не найден.") { }

    public NotFoundException(string message) : base(message) { }

    public NotFoundException(string message, Exception? innerException) : base(message, innerException) { }

    public NotFoundException(string entityName, object key)
        : base($"{entityName} с ключом '{key}' не найден(а).") { }
}