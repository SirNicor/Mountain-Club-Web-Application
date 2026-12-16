#nullable enable
using System;
using Domain.Exceptions;
using Npgsql;

namespace Infrastructure.Data;

public static class SqlErrorTranslator
{
    public static Exception Translate(Exception exception)
    {
        if (exception is not PostgresException pgException)
            return exception;

        return pgException.SqlState switch
        {
            "23505" => new DuplicateException(
                $"Unique constraint violation: {pgException.ConstraintName}. {pgException.Message}",
                pgException),

            "23503" => new BusinessException(
                $"Foreign key constraint violation: {pgException.ConstraintName}. {pgException.Message}",
                pgException),

            "23514" => new BusinessException(
                $"Check constraint violation: {pgException.ConstraintName}. {pgException.Message}",
                pgException),

            "23001" => new BusinessException(
                $"Restrict violation: {pgException.ConstraintName}. {pgException.Message}",
                pgException),

            _ => exception
        };
    }
}