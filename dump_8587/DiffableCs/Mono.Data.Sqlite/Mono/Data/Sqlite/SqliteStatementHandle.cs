namespace Mono.Data.Sqlite;

internal class SqliteStatementHandle : CriticalHandle
{

	public virtual bool IsInvalid
	{
		 get { } //Length: 9
	}

	private SqliteStatementHandle(IntPtr stmt) { }

	internal SqliteStatementHandle() { }

	public virtual bool get_IsInvalid() { }

	public static IntPtr op_Implicit(SqliteStatementHandle stmt) { }

	public static SqliteStatementHandle op_Implicit(IntPtr stmt) { }

	protected virtual bool ReleaseHandle() { }

}

