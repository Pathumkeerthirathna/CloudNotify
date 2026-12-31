using CloudNotify.Application.Exceptions;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Infrastructure.Common.Exceptions
{
    public static class DatabaseExceptionTranslator
    {
        public static Exception? TryTranslate(Exception exception)
        {
            ArgumentNullException.ThrowIfNull(exception);

            var sqlException = FindSqlException(exception);

            if (sqlException is null)
                return null;

            return sqlException.Number switch
            {
                2601 or 2627 => new DuplicateException(
                    "A record with the same unique value already exists.",
                    exception),

                _ => null
            };
        }

        private static SqlException? FindSqlException(Exception exception)
        {
            for (var current = exception;
                 current is not null;
                 current = current.InnerException!)
            {
                if (current is SqlException sqlException)
                    return sqlException;
            }

            return null;
        }
    }
}
