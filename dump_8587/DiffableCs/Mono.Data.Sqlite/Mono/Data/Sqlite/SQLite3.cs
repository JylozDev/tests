namespace Mono.Data.Sqlite;

internal class SQLite3 : SQLiteBase
{
	protected SqliteConnectionHandle _sql; //Field offset: 0x18
	protected string _fileName; //Field offset: 0x20
	protected bool _usePool; //Field offset: 0x28
	protected int _poolVersion; //Field offset: 0x2C
	private bool _buildingSchema; //Field offset: 0x30
	protected SqliteFunction[] _functionsArray; //Field offset: 0x38

	internal virtual int Changes
	{
		internal get { } //Length: 33
	}

	internal static string SQLiteVersion
	{
		internal get { } //Length: 86
	}

	internal virtual string Version
	{
		internal get { } //Length: 86
	}

	internal SQLite3(SQLiteDateFormats fmt) { }

	internal virtual IntPtr AggregateContext(IntPtr context) { }

	internal virtual void Bind_Blob(SqliteStatement stmt, int index, Byte[] blobData) { }

	internal virtual void Bind_DateTime(SqliteStatement stmt, int index, DateTime dt) { }

	internal virtual void Bind_Double(SqliteStatement stmt, int index, double value) { }

	internal virtual void Bind_Int32(SqliteStatement stmt, int index, int value) { }

	internal virtual void Bind_Int64(SqliteStatement stmt, int index, long value) { }

	internal virtual void Bind_Null(SqliteStatement stmt, int index) { }

	internal virtual int Bind_ParamCount(SqliteStatement stmt) { }

	internal virtual string Bind_ParamName(SqliteStatement stmt, int index) { }

	internal virtual void Bind_Text(SqliteStatement stmt, int index, string value) { }

	internal virtual void Close() { }

	internal virtual TypeAffinity ColumnAffinity(SqliteStatement stmt, int index) { }

	internal virtual int ColumnCount(SqliteStatement stmt) { }

	internal virtual string ColumnDatabaseName(SqliteStatement stmt, int index) { }

	internal virtual int ColumnIndex(SqliteStatement stmt, string columnName) { }

	internal virtual void ColumnMetaData(string dataBase, string table, string column, out string dataType, out string collateSequence, out bool notNull, out bool primaryKey, out bool autoIncrement) { }

	internal virtual string ColumnName(SqliteStatement stmt, int index) { }

	internal virtual string ColumnOriginalName(SqliteStatement stmt, int index) { }

	internal virtual string ColumnTableName(SqliteStatement stmt, int index) { }

	internal virtual string ColumnType(SqliteStatement stmt, int index, out TypeAffinity nAffinity) { }

	internal virtual void CreateCollation(string strCollation, SQLiteCollation func, SQLiteCollation func16) { }

	internal virtual void CreateFunction(string strFunction, int nArgs, bool needCollSeq, SQLiteCallback func, SQLiteCallback funcstep, SQLiteFinalCallback funcfinal) { }

	protected virtual void Dispose(bool bDisposing) { }

	internal virtual int get_Changes() { }

	internal static string get_SQLiteVersion() { }

	internal virtual string get_Version() { }

	internal virtual long GetBytes(SqliteStatement stmt, int index, int nDataOffset, Byte[] bDest, int nStart, int nLength) { }

	internal virtual int GetCursorForTable(SqliteStatement stmt, int db, int rootPage) { }

	internal virtual DateTime GetDateTime(SqliteStatement stmt, int index) { }

	internal virtual double GetDouble(SqliteStatement stmt, int index) { }

	internal virtual void GetIndexColumnExtendedInfo(string database, string index, string column, out int sortMode, out int onError, out string collationSequence) { }

	internal virtual int GetInt32(SqliteStatement stmt, int index) { }

	internal virtual long GetInt64(SqliteStatement stmt, int index) { }

	internal virtual long GetParamValueBytes(IntPtr p, int nDataOffset, Byte[] bDest, int nStart, int nLength) { }

	internal virtual double GetParamValueDouble(IntPtr ptr) { }

	internal virtual long GetParamValueInt64(IntPtr ptr) { }

	internal virtual string GetParamValueText(IntPtr ptr) { }

	internal virtual TypeAffinity GetParamValueType(IntPtr ptr) { }

	internal virtual long GetRowIdForCursor(SqliteStatement stmt, int cursor) { }

	internal virtual string GetText(SqliteStatement stmt, int index) { }

	internal virtual object GetValue(SqliteStatement stmt, int index, SQLiteType typ) { }

	internal virtual bool IsNull(SqliteStatement stmt, int index) { }

	internal virtual void Open(string strFilename, SQLiteOpenFlagsEnum flags, int maxPoolSize, bool usePool) { }

	internal virtual SqliteStatement Prepare(SqliteConnection cnn, string strSql, SqliteStatement previous, uint timeoutMS, out string strRemain) { }

	internal virtual int Reset(SqliteStatement stmt) { }

	internal virtual void ReturnBlob(IntPtr context, Byte[] value) { }

	internal virtual void ReturnDouble(IntPtr context, double value) { }

	internal virtual void ReturnError(IntPtr context, string value) { }

	internal virtual void ReturnInt64(IntPtr context, long value) { }

	internal virtual void ReturnNull(IntPtr context) { }

	internal virtual void ReturnText(IntPtr context, string value) { }

	internal virtual void SetCommitHook(SQLiteCommitCallback func) { }

	internal virtual void SetPassword(Byte[] passwordBytes) { }

	internal virtual void SetRollbackHook(SQLiteRollbackCallback func) { }

	internal virtual void SetTimeout(int nTimeoutMS) { }

	internal virtual void SetUpdateHook(SQLiteUpdateCallback func) { }

	internal virtual string SQLiteLastError() { }

	internal virtual bool Step(SqliteStatement stmt) { }

}

