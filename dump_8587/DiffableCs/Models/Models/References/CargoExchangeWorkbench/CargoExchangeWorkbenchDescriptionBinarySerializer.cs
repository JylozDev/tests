namespace Models.References.CargoExchangeWorkbench;

[Extension]
public static class CargoExchangeWorkbenchDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<OBB> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<OBB> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCargoExchangeWorkbenchDescription>b__1_0(IBinaryReadStream stream1, out OBB value1) { }

		internal void <WriteCargoExchangeWorkbenchDescription>b__0_0(IBinaryWriteStream stream1, OBB value1) { }

	}


	[Extension]
	public static bool TryReadCargoExchangeWorkbenchDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoExchangeWorkbenchDescription value0) { }

	[Extension]
	public static void WriteCargoExchangeWorkbenchDescription(IBinaryWriteStream stream0, CargoExchangeWorkbenchDescription value) { }

}

