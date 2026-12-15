namespace Models.References.Tattoo;

[Extension]
public static class TattooDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<Int32> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<Int32> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadTattooDescription>b__1_0(IBinaryReadStream stream1, out int value1) { }

		internal void <WriteTattooDescription>b__0_0(IBinaryWriteStream stream1, int value1) { }

	}


	[Extension]
	public static bool TryReadTattooDescription(IBinaryReadStream stream0, out TattooDescription value0) { }

	[Extension]
	public static void WriteTattooDescription(IBinaryWriteStream stream0, TattooDescription value) { }

}

