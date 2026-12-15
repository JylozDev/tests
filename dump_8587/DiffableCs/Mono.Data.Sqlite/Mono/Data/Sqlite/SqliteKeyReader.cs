namespace Mono.Data.Sqlite;

internal sealed class SqliteKeyReader : IDisposable
{
	private struct KeyInfo
	{
		internal string databaseName; //Field offset: 0x0
		internal string tableName; //Field offset: 0x8
		internal string columnName; //Field offset: 0x10
		internal int database; //Field offset: 0x18
		internal int rootPage; //Field offset: 0x1C
		internal int cursor; //Field offset: 0x20
		internal KeyQuery query; //Field offset: 0x28
		internal int column; //Field offset: 0x30

	}

	private sealed class KeyQuery : IDisposable
	{
		private SqliteCommand _command; //Field offset: 0x10
		internal SqliteDataReader _reader; //Field offset: 0x18

		internal bool IsValid
		{
			internal set { } //Length: 117
		}

		internal KeyQuery(SqliteConnection cnn, string database, string table, String[] columns) { }

		public override void Dispose() { }

		internal void set_IsValid(bool value) { }

		internal void Sync(long rowid) { }

	}

	private KeyInfo[] _keyInfo; //Field offset: 0x10
	private SqliteStatement _stmt; //Field offset: 0x18
	private bool _isValid; //Field offset: 0x20

	internal int Count
	{
		internal get { } //Length: 18
	}

	internal SqliteKeyReader(SqliteConnection cnn, SqliteDataReader reader, SqliteStatement stmt) { }

	internal void AppendSchemaTable(DataTable tbl) { }

	public override void Dispose() { }

	internal int get_Count() { }

	internal bool GetBoolean(int i) { }

	internal string GetDataTypeName(int i) { }

	internal Type GetFieldType(int i) { }

	internal int GetInt32(int i) { }

	internal long GetInt64(int i) { }

	internal string GetName(int i) { }

	internal int GetOrdinal(string name) { }

	internal string GetString(int i) { }

	internal object GetValue(int i) { }

	internal bool IsDBNull(int i) { }

	internal void Reset() { }

	internal void Sync(int i) { }

	internal void Sync() { }

}

