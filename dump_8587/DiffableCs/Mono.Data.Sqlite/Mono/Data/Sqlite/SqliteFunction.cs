namespace Mono.Data.Sqlite;

public abstract class SqliteFunction : IDisposable
{
	private class AggregateData
	{
		internal int _count; //Field offset: 0x10
		internal object _data; //Field offset: 0x18

		public AggregateData() { }

	}

	private static List<SqliteFunctionAttribute> _registeredFunctions; //Field offset: 0x0
	internal SQLiteBase _base; //Field offset: 0x10
	private Dictionary<Int64, AggregateData> _contextDataList; //Field offset: 0x18
	private SQLiteCallback _InvokeFunc; //Field offset: 0x20
	private SQLiteCallback _StepFunc; //Field offset: 0x28
	private SQLiteFinalCallback _FinalFunc; //Field offset: 0x30
	private SQLiteCollation _CompareFunc; //Field offset: 0x38
	private SQLiteCollation _CompareFunc16; //Field offset: 0x40
	internal IntPtr _context; //Field offset: 0x48

	private static SqliteFunction() { }

	internal static SqliteFunction[] BindFunctions(SQLiteBase sqlbase) { }

	public override int Compare(string param1, string param2) { }

	internal int CompareCallback(IntPtr ptr, int len1, IntPtr ptr1, int len2, IntPtr ptr2) { }

	internal int CompareCallback16(IntPtr ptr, int len1, IntPtr ptr1, int len2, IntPtr ptr2) { }

	internal Object[] ConvertParams(int nArgs, IntPtr argsptr) { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	public override object Final(object contextData) { }

	internal void FinalCallback(IntPtr context) { }

	public override object Invoke(Object[] args) { }

	internal void ScalarCallback(IntPtr context, int nArgs, IntPtr argsptr) { }

	private void SetReturnValue(IntPtr context, object returnValue) { }

	public override void Step(Object[] args, int stepNumber, ref object contextData) { }

	internal void StepCallback(IntPtr context, int nArgs, IntPtr argsptr) { }

}

