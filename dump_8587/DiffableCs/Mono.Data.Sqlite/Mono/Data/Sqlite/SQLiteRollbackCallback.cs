namespace Mono.Data.Sqlite;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class SQLiteRollbackCallback : MulticastDelegate
{

	public SQLiteRollbackCallback(object object, IntPtr method) { }

	public override void Invoke(IntPtr puser) { }

}

