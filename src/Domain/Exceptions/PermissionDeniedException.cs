#nullable enable

using System;

namespace Domain.Exceptions;

public class PermissionDeniedException : BusinessException
{
    public PermissionDeniedException() : base("Недостаточно прав для выполнения операции.") { }

    public PermissionDeniedException(string message) : base(message) { }

    public PermissionDeniedException(string message, Exception? innerException) : base(message, innerException) { }

    public PermissionDeniedException(string pageKey, string activityKey)
        : base($"Отсутствует право '{activityKey}' на странице '{pageKey}'.") { }
}