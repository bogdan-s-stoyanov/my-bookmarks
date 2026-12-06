using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace MyBookmarks.Data.Helpers
{
    internal static class SqlServerExceptionHelper
    {
        public static bool IsUniqueConstraintViolation(DbUpdateException exception)
        {
            if (exception.InnerException is not SqlException sqlException)
            {
                return false;
            }

            // SQL Server reports duplicate unique-index or constraint values with these codes.
            const int duplicateIndex = 2601;
            const int duplicateConstraint = 2627;

            return sqlException.Number == duplicateIndex ||
                   sqlException.Number == duplicateConstraint;
        }
    }
}
