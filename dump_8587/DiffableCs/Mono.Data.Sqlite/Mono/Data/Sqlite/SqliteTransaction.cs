namespace Mono.Data.Sqlite;

public sealed class SqliteTransaction : DbTransaction
{
	internal SqliteConnection _cnn; //Field offset: 0x18
	internal long _version; //Field offset: 0x20
	private IsolationLevel _level; //Field offset: 0x28

	public SqliteConnection Connection
	{
		 get { } //Length: 5
	}

	internal SqliteTransaction(SqliteConnection connection, bool deferredLock) { }

	protected virtual void Dispose(bool disposing) { }

	public SqliteConnection get_Connection() { }

	internal static void IssueRollback(SqliteConnection cnn) { }

	internal bool IsValid(bool throwError) { }

	public virtual void Rollback() { }

}

