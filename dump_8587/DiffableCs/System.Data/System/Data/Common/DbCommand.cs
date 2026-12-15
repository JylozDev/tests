namespace System.Data.Common;

public abstract class DbCommand : Component, IDbCommand, IDisposable, IAsyncDisposable
{

	[DefaultValue(null)]
	[RefreshProperties(RefreshProperties::All (1))]
	public abstract string CommandText
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract int CommandTimeout
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[DefaultValue(CommandType::Text (1))]
	[RefreshProperties(RefreshProperties::All (1))]
	public abstract CommandType CommandType
	{
		 set { } //Length: 0
	}

	[Browsable(False)]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public DbConnection Connection
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	protected abstract DbConnection DbConnection
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected abstract DbParameterCollection DbParameterCollection
	{
		 get { } //Length: 0
	}

	protected abstract DbTransaction DbTransaction
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[Browsable(False)]
	[DefaultValue(True)]
	[DesignOnly(True)]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public abstract bool DesignTimeVisible
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[Browsable(False)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public DbParameterCollection Parameters
	{
		 get { } //Length: 20
	}

	[Browsable(False)]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility::Hidden (0))]
	public DbTransaction Transaction
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	[DefaultValue(UpdateRowSource::Both (3))]
	public abstract UpdateRowSource UpdatedRowSource
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected DbCommand() { }

	protected abstract DbParameter CreateDbParameter() { }

	public DbParameter CreateParameter() { }

	public override ValueTask DisposeAsync() { }

	protected abstract DbDataReader ExecuteDbDataReader(CommandBehavior behavior) { }

	public abstract int ExecuteNonQuery() { }

	public DbDataReader ExecuteReader(CommandBehavior behavior) { }

	public abstract object ExecuteScalar() { }

	public abstract string get_CommandText() { }

	public abstract int get_CommandTimeout() { }

	public DbConnection get_Connection() { }

	protected abstract DbConnection get_DbConnection() { }

	protected abstract DbParameterCollection get_DbParameterCollection() { }

	protected abstract DbTransaction get_DbTransaction() { }

	public abstract bool get_DesignTimeVisible() { }

	public DbParameterCollection get_Parameters() { }

	public DbTransaction get_Transaction() { }

	public abstract UpdateRowSource get_UpdatedRowSource() { }

	public abstract void set_CommandText(string value) { }

	public abstract void set_CommandTimeout(int value) { }

	public abstract void set_CommandType(CommandType value) { }

	public void set_Connection(DbConnection value) { }

	protected abstract void set_DbConnection(DbConnection value) { }

	protected abstract void set_DbTransaction(DbTransaction value) { }

	public abstract void set_DesignTimeVisible(bool value) { }

	public void set_Transaction(DbTransaction value) { }

	public abstract void set_UpdatedRowSource(UpdateRowSource value) { }

}

