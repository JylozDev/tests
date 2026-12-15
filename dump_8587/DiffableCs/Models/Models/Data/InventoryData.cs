namespace Models.Data;

public class InventoryData : ReferenceMapData<InventorySlotDescription, InventorySlotData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InventorySlotDescription, InventorySlotData> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal InventorySlotData <.ctor>b__3_0(InventorySlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly InventoryCellsSizeDescription <Description>k__BackingField; //Field offset: 0x28

	public InventoryCellsSizeDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryData(InventoryCellsSizeDescription description) { }

	[CompilerGenerated]
	public InventoryCellsSizeDescription get_Description() { }

}

