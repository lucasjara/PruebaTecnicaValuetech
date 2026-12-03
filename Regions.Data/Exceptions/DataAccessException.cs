using Microsoft.Data.SqlClient;

namespace Regions.Data.Exceptions;

public sealed class DataAccessException : Exception
{
    public string StoredProcedure { get; }

    public bool IsTimeout { get; }

    public bool IsConnectionError { get; }

    public DataAccessException(string storedProcedure, SqlException exception)
        : base("A database error occurred while executing a stored procedure.", exception)
    {
        StoredProcedure = storedProcedure;
        IsTimeout = exception.Number is -2 or 2;
        IsConnectionError = IsConnectionErrorCode(exception.Number);
    }

    private static bool IsConnectionErrorCode(int number)
    {
        return number is 4060 or 53 or 40197 or 40613 or 10 or 233 or 20;
    }
}