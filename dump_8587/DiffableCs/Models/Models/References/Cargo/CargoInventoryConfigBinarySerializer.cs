namespace Models.References.Cargo;

[Extension]
public static class CargoInventoryConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<CargoInventorySlotDescription> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<CargoInventorySlotDescription> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCargoInventoryConfig>b__1_0(IBinaryReadStream stream1, out CargoInventorySlotDescription value1) { }

		internal void <WriteCargoInventoryConfig>b__0_0(IBinaryWriteStream stream1, CargoInventorySlotDescription value1) { }

	}


	[Extension]
	public static bool TryReadCargoInventoryConfig(IBinaryReadStream stream0, out CargoInventoryConfig value0) { }

	[Extension]
	public static void WriteCargoInventoryConfig(IBinaryWriteStream stream0, CargoInventoryConfig value) { }

}

