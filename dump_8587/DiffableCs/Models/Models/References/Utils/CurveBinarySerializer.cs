namespace Models.References.Utils;

[Extension]
public static class CurveBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<Single> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<Single> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCurve>b__1_0(IBinaryReadStream stream1, out float value1) { }

		internal void <WriteCurve>b__0_0(IBinaryWriteStream stream1, float value1) { }

	}


	[Extension]
	public static bool TryReadCurve(IBinaryReadStream stream0, out Curve value0) { }

	[Extension]
	public static void WriteCurve(IBinaryWriteStream stream0, Curve value) { }

}

