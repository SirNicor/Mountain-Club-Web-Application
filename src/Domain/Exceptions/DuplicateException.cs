#nullable enable

using System;

namespace Domain.Exceptions;

public class DuplicateException : BusinessException
{
    public DuplicateException() : base("Нарушено ограничение уникальности.") { }

    public DuplicateException(string message) : base(message) { }

    public DuplicateException(string message, Exception? innerException) : base(message, innerException) { }

    public DuplicateException(string entityName, string field, object value)
        : base($"{entityName}: значение '{value}' поля '{field}' уже существует.") { }
}