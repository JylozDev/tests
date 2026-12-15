namespace Mono.Data.Sqlite;

public sealed class SqliteException : DbException
{
	private static String[] _errorMessages; //Field offset: 0x0
	private SQLiteErrorCode _errorCode; //Field offset: 0x90

	private static SqliteException() { }

	private SqliteException(SerializationInfo info, StreamingContext context) { }

	public SqliteException(int errorCode, string extendedInformation) { }

	public SqliteException() { }

	private static string GetStockErrorMessage(int errorCode, string errorMessage) { }

}

