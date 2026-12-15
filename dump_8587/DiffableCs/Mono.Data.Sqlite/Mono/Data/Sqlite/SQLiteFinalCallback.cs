namespace Mono.Data.Sqlite;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class SQLiteFinalCallback : MulticastDelegate
{

	public SQLiteFinalCallback(object object, IntPtr method) { }

	public override void Invoke(IntPtr context) { }

}

