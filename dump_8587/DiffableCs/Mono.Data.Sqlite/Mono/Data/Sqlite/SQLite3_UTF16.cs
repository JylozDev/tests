namespace Mono.Data.Sqlite;

internal class SQLite3_UTF16 : SQLite3
{

	internal SQLite3_UTF16(SQLiteDateFormats fmt) { }

	internal virtual void Bind_DateTime(SqliteStatement stmt, int index, DateTime dt) { }

	internal virtual void Bind_Text(SqliteStatement stmt, int index, string value) { }

	internal virtual string ColumnDatabaseName(SqliteStatement stmt, int index) { }

	internal virtual string ColumnName(SqliteStatement stmt, int index) { }

	internal virtual string ColumnOriginalName(SqliteStatement stmt, int index) { }

	internal virtual string ColumnTableName(SqliteStatement stmt, int index) { }

	internal virtual DateTime GetDateTime(SqliteStatement stmt, int index) { }

	internal virtual string GetParamValueText(IntPtr ptr) { }

	internal virtual string GetText(SqliteStatement stmt, int index) { }

	internal virtual void Open(string strFilename, SQLiteOpenFlagsEnum flags, int maxPoolSize, bool usePool) { }

	internal virtual void ReturnError(IntPtr context, string value) { }

	internal virtual void ReturnText(IntPtr context, string value) { }

	public virtual string ToString(IntPtr b, int nbytelen) { }

	public static string UTF16ToString(IntPtr b, int nbytelen) { }

}

