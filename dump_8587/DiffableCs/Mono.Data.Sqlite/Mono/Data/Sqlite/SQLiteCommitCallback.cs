namespace Mono.Data.Sqlite;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class SQLiteCommitCallback : MulticastDelegate
{

	public SQLiteCommitCallback(object object, IntPtr method) { }

	public override int Invoke(IntPtr puser) { }

}

