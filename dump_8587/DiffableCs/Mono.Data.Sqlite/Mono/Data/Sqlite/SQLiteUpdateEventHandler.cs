namespace Mono.Data.Sqlite;

public sealed class SQLiteUpdateEventHandler : MulticastDelegate
{

	public SQLiteUpdateEventHandler(object object, IntPtr method) { }

	public override void Invoke(object sender, UpdateEventArgs e) { }

}

