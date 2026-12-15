namespace System.Data.Common;

public abstract class DbConnection : Component, IDisposable, IAsyncDisposable
{

	[DefaultValue(null)]
	[RecommendedAsConfigurable(True)]
	[RefreshProperties(RefreshProperties::All (1))]
	[SettingsBindable(True)]
	public abstract string ConnectionString
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[Browsable(False)]
	public abstract ConnectionState State
	{
		 get { } //Length: 0
	}

	protected DbConnection() { }

	protected abstract DbTransaction BeginDbTransaction(IsolationLevel isolationLevel) { }

	public abstract void Close() { }

	public DbCommand CreateCommand() { }

	protected abstract DbCommand CreateDbCommand() { }

	public override ValueTask DisposeAsync() { }

	public override void EnlistTransaction(Transaction transaction) { }

	public abstract string get_ConnectionString() { }

	public abstract ConnectionState get_State() { }

	public override DataTable GetSchema(string collectionName) { }

	public override DataTable GetSchema(string collectionName, String[] restrictionValues) { }

	public abstract void Open() { }

	public abstract void set_ConnectionString(string value) { }

}

