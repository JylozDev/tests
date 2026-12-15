namespace Mono.Data.Sqlite;

[Designer("SQLite.Designer.SqliteCommandDesigner, SQLite.Designer, Version=1.0.36.0, Culture=neutral, PublicKeyToken=db937bc2d44ff139")]
[ToolboxItem(True)]
public sealed class SqliteCommand : DbCommand, ICloneable
{
	private string _commandText; //Field offset: 0x28
	private SqliteConnection _cnn; //Field offset: 0x30
	private long _version; //Field offset: 0x38
	private WeakReference _activeReader; //Field offset: 0x40
	internal int _commandTimeout; //Field offset: 0x48
	private bool _designTimeVisible; //Field offset: 0x4C
	private UpdateRowSource _updateRowSource; //Field offset: 0x50
	private SqliteParameterCollection _parameterCollection; //Field offset: 0x58
	internal List<SqliteStatement> _statementList; //Field offset: 0x60
	internal string _remainingText; //Field offset: 0x68
	private SqliteTransaction _transaction; //Field offset: 0x70

	[DefaultValue(null)]
	[Editor("Microsoft.VSDesigner.Data.SQL.Design.SqlCommandTextEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[RefreshProperties(RefreshProperties::All (1))]
	public virtual string CommandText
	{
		 get { } //Length: 5
		 set { } //Length: 175
	}

	[DefaultValue(30)]
	public virtual int CommandTimeout
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DefaultValue(CommandType::Text (1))]
	[RefreshProperties(RefreshProperties::All (1))]
	public virtual CommandType CommandType
	{
		 set { } //Length: 80
	}

	[DefaultValue(null)]
	[Editor("Microsoft.VSDesigner.Data.Design.DbConnectionEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public SqliteConnection Connection
	{
		 get { } //Length: 5
		 set { } //Length: 185
	}

	protected virtual DbConnection DbConnection
	{
		 get { } //Length: 5
		 set { } //Length: 102
	}

	protected virtual DbParameterCollection DbParameterCollection
	{
		 get { } //Length: 5
	}

	protected virtual DbTransaction DbTransaction
	{
		 get { } //Length: 5
		 set { } //Length: 102
	}

	[Browsable(False)]
	[DefaultValue(True)]
	[DesignOnly(True)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public virtual bool DesignTimeVisible
	{
		 get { } //Length: 5
		 set { } //Length: 89
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility::Content (2))]
	public SqliteParameterCollection Parameters
	{
		 get { } //Length: 5
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public SqliteTransaction Transaction
	{
		 get { } //Length: 5
		 set { } //Length: 271
	}

	[DefaultValue(UpdateRowSource::None (0))]
	public virtual UpdateRowSource UpdatedRowSource
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public SqliteCommand(string commandText, SqliteConnection connection) { }

	public SqliteCommand(SqliteConnection connection) { }

	private SqliteCommand(SqliteCommand source) { }

	public SqliteCommand(string commandText, SqliteConnection connection, SqliteTransaction transaction) { }

	internal SqliteStatement BuildNextCommand() { }

	internal void ClearCommands() { }

	internal void ClearDataReader() { }

	public override object Clone() { }

	protected virtual DbParameter CreateDbParameter() { }

	public SqliteParameter CreateParameter() { }

	protected virtual void Dispose(bool disposing) { }

	protected virtual DbDataReader ExecuteDbDataReader(CommandBehavior behavior) { }

	public virtual int ExecuteNonQuery() { }

	public SqliteDataReader ExecuteReader() { }

	public SqliteDataReader ExecuteReader(CommandBehavior behavior) { }

	public virtual object ExecuteScalar() { }

	public virtual string get_CommandText() { }

	public virtual int get_CommandTimeout() { }

	public SqliteConnection get_Connection() { }

	protected virtual DbConnection get_DbConnection() { }

	protected virtual DbParameterCollection get_DbParameterCollection() { }

	protected virtual DbTransaction get_DbTransaction() { }

	public virtual bool get_DesignTimeVisible() { }

	public SqliteParameterCollection get_Parameters() { }

	public SqliteTransaction get_Transaction() { }

	public virtual UpdateRowSource get_UpdatedRowSource() { }

	internal SqliteStatement GetStatement(int index) { }

	private void InitializeForReader() { }

	public virtual void set_CommandText(string value) { }

	public virtual void set_CommandTimeout(int value) { }

	public virtual void set_CommandType(CommandType value) { }

	public void set_Connection(SqliteConnection value) { }

	protected virtual void set_DbConnection(DbConnection value) { }

	protected virtual void set_DbTransaction(DbTransaction value) { }

	public virtual void set_DesignTimeVisible(bool value) { }

	public void set_Transaction(SqliteTransaction value) { }

	public virtual void set_UpdatedRowSource(UpdateRowSource value) { }

}

