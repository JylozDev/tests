namespace Mono.Data.Sqlite;

public sealed class SqliteConnection : DbConnection, ICloneable
{
	[CompilerGenerated]
	private static Dictionary<String, Int32> <>f__switch$map1; //Field offset: 0x0
	[CompilerGenerated]
	private static Dictionary<String, Int32> <>f__switch$map2; //Field offset: 0x8
	private ConnectionState _connectionState; //Field offset: 0x28
	private string _connectionString; //Field offset: 0x30
	internal int _transactionLevel; //Field offset: 0x38
	private IsolationLevel _defaultIsolation; //Field offset: 0x3C
	internal SQLiteEnlistment _enlistment; //Field offset: 0x40
	internal SQLiteBase _sql; //Field offset: 0x48
	private string _dataSource; //Field offset: 0x50
	private Byte[] _password; //Field offset: 0x58
	private int _defaultTimeout; //Field offset: 0x60
	internal bool _binaryGuid; //Field offset: 0x64
	internal long _version; //Field offset: 0x68
	private SQLiteUpdateCallback _updateCallback; //Field offset: 0x70
	private SQLiteCommitCallback _commitCallback; //Field offset: 0x78
	private SQLiteRollbackCallback _rollbackCallback; //Field offset: 0x80
	private SQLiteUpdateEventHandler _updateHandler; //Field offset: 0x88
	private SQLiteCommitHandler _commitHandler; //Field offset: 0x90
	private EventHandler _rollbackHandler; //Field offset: 0x98
	private StateChangeEventHandler StateChange; //Field offset: 0xA0

	[DefaultValue(null)]
	[Editor("SQLite.Designer.SqliteConnectionStringEditor, SQLite.Designer, Version=1.0.36.0, Culture=neutral, PublicKeyToken=db937bc2d44ff139", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[RefreshProperties(RefreshProperties::All (1))]
	public virtual string ConnectionString
	{
		 get { } //Length: 5
		 set { } //Length: 148
	}

	public int DefaultTimeout
	{
		 get { } //Length: 4
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public virtual ConnectionState State
	{
		 get { } //Length: 4
	}

	public SqliteConnection() { }

	public SqliteConnection(string connectionString) { }

	public SqliteConnection(SqliteConnection connection) { }

	protected virtual DbTransaction BeginDbTransaction(IsolationLevel isolationLevel) { }

	public SqliteTransaction BeginTransaction() { }

	public override object Clone() { }

	public virtual void Close() { }

	public SqliteCommand CreateCommand() { }

	protected virtual DbCommand CreateDbCommand() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual void EnlistTransaction(Transaction transaction) { }

	private string ExpandFileName(string sourceFile) { }

	internal static string FindKey(SortedList<String, String> items, string key, string defValue) { }

	public virtual string get_ConnectionString() { }

	public int get_DefaultTimeout() { }

	public virtual ConnectionState get_State() { }

	public virtual DataTable GetSchema(string collectionName) { }

	public virtual DataTable GetSchema(string collectionName, String[] restrictionValues) { }

	internal static void MapMonoKeyword(String[] arPiece, SortedList<String, String> ls) { }

	internal static string MapMonoUriPath(string path) { }

	internal static string MapUriPath(string path) { }

	internal void OnStateChange(ConnectionState newState) { }

	public virtual void Open() { }

	internal static SortedList<String, String> ParseConnectionString(string connectionString) { }

	private DataTable Schema_Catalogs(string strCatalog) { }

	private DataTable Schema_Columns(string strCatalog, string strTable, string strColumn) { }

	private DataTable Schema_DataSourceInformation() { }

	private DataTable Schema_DataTypes() { }

	private DataTable Schema_ForeignKeys(string strCatalog, string strTable, string strKeyName) { }

	private DataTable Schema_IndexColumns(string strCatalog, string strTable, string strIndex, string strColumn) { }

	private DataTable Schema_Indexes(string strCatalog, string strTable, string strIndex) { }

	private static DataTable Schema_MetaDataCollections() { }

	private static DataTable Schema_ReservedWords() { }

	private DataTable Schema_Tables(string strCatalog, string strTable, string strType) { }

	private DataTable Schema_Triggers(string catalog, string table, string triggerName) { }

	private DataTable Schema_ViewColumns(string strCatalog, string strView, string strColumn) { }

	private DataTable Schema_Views(string strCatalog, string strView) { }

	public virtual void set_ConnectionString(string value) { }

}

