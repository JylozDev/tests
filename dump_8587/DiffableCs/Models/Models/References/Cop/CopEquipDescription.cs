namespace Models.References.Cop;

[BinarySerializable]
public class CopEquipDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public InventoryItemDescription primaryWeapon; //Field offset: 0x10
		public InventoryItemDescription secondaryWeapon; //Field offset: 0x18
		public InventoryItemDescription backpack; //Field offset: 0x20
		public InventoryItemDescription vest; //Field offset: 0x28
		public InventoryItemDescription belt; //Field offset: 0x30

		public <>c__DisplayClass34_0() { }

		internal InventoryItemDescription <New>b__0() { }

		internal InventoryItemDescription <New>b__1() { }

		internal InventoryItemDescription <New>b__2() { }

		internal InventoryItemDescription <New>b__3() { }

		internal InventoryItemDescription <New>b__4() { }

	}

	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <PrimaryWeaponFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <SecondaryWeaponFunc>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <BackpackFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <VestFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <BeltFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyList<InventoryItemWithAmount> <InventoryItems>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<PocketSlotDescription, InventoryItemWithAmount>> <PocketItemsLazy>k__BackingField; //Field offset: 0x40

	public InventoryItemDescription Backpack
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> BackpackFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription Belt
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> BeltFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<InventoryItemWithAmount> InventoryItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> PocketItems
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<PocketSlotDescription, InventoryItemWithAmount>> PocketItemsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription PrimaryWeapon
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> PrimaryWeaponFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription SecondaryWeapon
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> SecondaryWeaponFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription Vest
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> VestFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CopEquipDescription(Func<InventoryItemDescription> primaryWeaponFunc, Func<InventoryItemDescription> secondaryWeaponFunc, Func<InventoryItemDescription> backpackFunc, Func<InventoryItemDescription> vestFunc, Func<InventoryItemDescription> beltFunc, IReadOnlyList<InventoryItemWithAmount> inventoryItems, Lazy<IReadOnlyDictionary`2<PocketSlotDescription, InventoryItemWithAmount>> pocketItemsLazy) { }

	public InventoryItemDescription get_Backpack() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_BackpackFunc() { }

	public InventoryItemDescription get_Belt() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_BeltFunc() { }

	[CompilerGenerated]
	public IReadOnlyList<InventoryItemWithAmount> get_InventoryItems() { }

	public IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> get_PocketItems() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<PocketSlotDescription, InventoryItemWithAmount>> get_PocketItemsLazy() { }

	public InventoryItemDescription get_PrimaryWeapon() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_PrimaryWeaponFunc() { }

	public InventoryItemDescription get_SecondaryWeapon() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_SecondaryWeaponFunc() { }

	public InventoryItemDescription get_Vest() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_VestFunc() { }

	public static CopEquipDescription New(InventoryItemDescription primaryWeapon, InventoryItemDescription secondaryWeapon, InventoryItemDescription backpack, InventoryItemDescription vest, InventoryItemDescription belt, IReadOnlyList<InventoryItemWithAmount> inventoryItems, IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> pocketItems) { }

}

