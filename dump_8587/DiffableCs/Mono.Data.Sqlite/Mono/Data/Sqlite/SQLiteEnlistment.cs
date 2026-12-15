namespace Mono.Data.Sqlite;

internal class SQLiteEnlistment : IEnlistmentNotification
{
	internal SqliteTransaction _transaction; //Field offset: 0x10
	internal Transaction _scope; //Field offset: 0x18
	internal bool _disposeConnection; //Field offset: 0x20

	internal SQLiteEnlistment(SqliteConnection cnn, Transaction scope) { }

	private void Cleanup(SqliteConnection cnn) { }

	public override void Rollback(Enlistment enlistment) { }

}

