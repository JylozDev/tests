namespace Mono.Data.Sqlite;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class SQLiteUpdateCallback : MulticastDelegate
{

	public SQLiteUpdateCallback(object object, IntPtr method) { }

	public override void Invoke(IntPtr puser, int type, IntPtr database, IntPtr table, long rowid) { }

}

