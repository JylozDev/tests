namespace Models.Data;

public class InventoryItemsData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EquipSlotDescription, EquipSlotData> <>9__0_0; //Field offset: 0x8
		public static Func<EquipAmmoOrArmorSlotDescription, IPrimitiveData`1<Int32>> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal EquipSlotData <.ctor>b__0_0(EquipSlotDescription description) { }

		internal IPrimitiveData<Int32> <.ctor>b__0_1(EquipAmmoOrArmorSlotDescription description) { }

	}

	[CompilerGenerated]
	private readonly InventoryData <Inventory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<EquipSlotDescription, EquipSlotData> <EquipSlots>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData`1<Int32>> <EquipAmmo>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly PocketsData <Pockets>k__BackingField; //Field offset: 0x38

	public ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData`1<Int32>> EquipAmmo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<EquipSlotDescription, EquipSlotData> EquipSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryData Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PocketsData Pockets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemsData() { }

	[CompilerGenerated]
	public ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData`1<Int32>> get_EquipAmmo() { }

	[CompilerGenerated]
	public ReferenceMapData<EquipSlotDescription, EquipSlotData> get_EquipSlots() { }

	[CompilerGenerated]
	public InventoryData get_Inventory() { }

	[CompilerGenerated]
	public PocketsData get_Pockets() { }

}

