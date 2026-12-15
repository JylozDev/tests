namespace Models.References.Car.Settings;

[Extension]
public static class CarConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<Byte> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<Single> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<Byte> <>9__1_0; //Field offset: 0x18
		public static ItemReadDelegate<Single> <>9__1_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCarConfig>b__1_0(IBinaryReadStream stream1, out byte key1) { }

		internal bool <TryReadCarConfig>b__1_1(IBinaryReadStream stream1, out float value1) { }

		internal void <WriteCarConfig>b__0_0(IBinaryWriteStream stream1, byte key1) { }

		internal void <WriteCarConfig>b__0_1(IBinaryWriteStream stream1, float value1) { }

	}


	[Extension]
	public static bool TryReadCarConfig(IBinaryReadStream stream0, out CarConfig value0) { }

	[Extension]
	public static void WriteCarConfig(IBinaryWriteStream stream0, CarConfig value) { }

}

