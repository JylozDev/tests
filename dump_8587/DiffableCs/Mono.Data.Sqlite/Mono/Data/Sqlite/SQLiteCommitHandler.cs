namespace Mono.Data.Sqlite;

public sealed class SQLiteCommitHandler : MulticastDelegate
{

	public SQLiteCommitHandler(object object, IntPtr method) { }

	public override void Invoke(object sender, CommitEventArgs e) { }

}

