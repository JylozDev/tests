namespace Mono.Data.Sqlite;

internal class SqliteConnectionHandle : CriticalHandle
{

	public virtual bool IsInvalid
	{
		 get { } //Length: 9
	}

	private SqliteConnectionHandle(IntPtr db) { }

	internal SqliteConnectionHandle() { }

	public virtual bool get_IsInvalid() { }

	public static IntPtr op_Implicit(SqliteConnectionHandle db) { }

	public static SqliteConnectionHandle op_Implicit(IntPtr db) { }

	protected virtual bool ReleaseHandle() { }

}

