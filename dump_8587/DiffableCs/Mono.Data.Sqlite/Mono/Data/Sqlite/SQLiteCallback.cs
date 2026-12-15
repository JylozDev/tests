namespace Mono.Data.Sqlite;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class SQLiteCallback : MulticastDelegate
{

	public SQLiteCallback(object object, IntPtr method) { }

	public override void Invoke(IntPtr context, int nArgs, IntPtr argsptr) { }

}

