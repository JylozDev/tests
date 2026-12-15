namespace Mono.Data.Sqlite;

[DefaultMember("Item")]
public sealed class SqliteDataReader : DbDataReader
{
	private SqliteCommand _command; //Field offset: 0x18
	private int _activeStatementIndex; //Field offset: 0x20
	private SqliteStatement _activeStatement; //Field offset: 0x28
	private int _readingState; //Field offset: 0x30
	private int _rowsAffected; //Field offset: 0x34
	private int _fieldCount; //Field offset: 0x38
	private SQLiteType[] _fieldTypeArray; //Field offset: 0x40
	private CommandBehavior _commandBehavior; //Field offset: 0x48
	internal bool _disposeCommand; //Field offset: 0x4C
	private SqliteKeyReader _keyInfo; //Field offset: 0x50
	internal long _version; //Field offset: 0x58

	public virtual int FieldCount
	{
		 get { } //Length: 72
	}

	public virtual object Item
	{
		 get { } //Length: 297
	}

	public virtual object Item
	{
		 get { } //Length: 8
	}

	public virtual int RecordsAffected
	{
		 get { } //Length: 13
	}

	public virtual int VisibleFieldCount
	{
		 get { } //Length: 25
	}

	internal SqliteDataReader(SqliteCommand cmd, CommandBehavior behave) { }

	private void CheckClosed() { }

	private void CheckValidRow() { }

	public virtual void Close() { }

	public virtual int get_FieldCount() { }

	public virtual object get_Item(string name) { }

	public virtual object get_Item(int i) { }

	public virtual int get_RecordsAffected() { }

	public virtual int get_VisibleFieldCount() { }

	public virtual bool GetBoolean(int i) { }

	public virtual string GetDataTypeName(int i) { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual Type GetFieldType(int i) { }

	public virtual int GetInt32(int i) { }

	public virtual long GetInt64(int i) { }

	public virtual string GetName(int i) { }

	public virtual int GetOrdinal(string name) { }

	internal DataTable GetSchemaTable(bool wantUniqueInfo, bool wantDefaultValue) { }

	public virtual DataTable GetSchemaTable() { }

	private SQLiteType GetSQLiteType(int i) { }

	public virtual string GetString(int i) { }

	public virtual object GetValue(int i) { }

	public virtual int GetValues(Object[] values) { }

	public virtual bool IsDBNull(int i) { }

	private void LoadKeyInfo() { }

	public virtual bool NextResult() { }

	public virtual bool Read() { }

	private TypeAffinity VerifyType(int i, DbType typ) { }

}

