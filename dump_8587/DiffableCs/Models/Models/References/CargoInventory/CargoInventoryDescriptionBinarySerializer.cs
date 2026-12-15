namespace Models.References.CargoInventory;

[Extension]
public static class CargoInventoryDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<CargoInventorySlotDescription> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<CargoInventorySlotDescription> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCargoInventoryDescription>b__1_0(IBinaryReadStream stream1, out CargoInventorySlotDescription value1) { }

		internal void <WriteCargoInventoryDescription>b__0_0(IBinaryWriteStream stream1, CargoInventorySlotDescription value1) { }

	}


	[Extension]
	public static bool TryReadCargoInventoryDescription(IBinaryReadStream stream0, out CargoInventoryDescription value0) { }

	[Extension]
	public static void WriteCargoInventoryDescription(IBinaryWriteStream stream0, CargoInventoryDescription value) { }

}

