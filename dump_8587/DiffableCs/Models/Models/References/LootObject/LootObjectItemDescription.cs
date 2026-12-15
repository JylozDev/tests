namespace Models.References.LootObject;

[BinarySerializable]
public class LootObjectItemDescription : EnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemDescriptionFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <Count>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <Durability>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly int <TakeTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<LootObjectCollidersDescription> <LootObjectCollidersFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <CostItemDescriptionFunc>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<GrandHeistDescription> <GrandHeistDescriptionFunc>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Func<AchievementDescription> <StealingAchievementDescriptionFunc>k__BackingField; //Field offset: 0x50

	public AchievementDescription AchievementDescription
	{
		 get { } //Length: 37
	}

	public int Ammo
	{
		 get { } //Length: 104
	}

	public InventoryItemDescription CostItemDescription
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> CostItemDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int Durability
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public GrandHeistDescription GrandHeistDescription
	{
		 get { } //Length: 37
	}

	public Func<GrandHeistDescription> GrandHeistDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription ItemDescription
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ItemDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootObjectCollidersDescription LootObjectColliders
	{
		 get { } //Length: 37
	}

	public Func<LootObjectCollidersDescription> LootObjectCollidersFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<AchievementDescription> StealingAchievementDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int TakeTime
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public LootObjectItemDescription(string id, int index, Func<InventoryItemDescription> itemDescriptionFunc, int count, int durability, int takeTime, Func<LootObjectCollidersDescription> lootObjectCollidersFunc, Func<InventoryItemDescription> costItemDescriptionFunc, Func<GrandHeistDescription> grandHeistDescriptionFunc, Func<AchievementDescription> stealingAchievementDescriptionFunc) { }

	public AchievementDescription get_AchievementDescription() { }

	public int get_Ammo() { }

	public InventoryItemDescription get_CostItemDescription() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_CostItemDescriptionFunc() { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	public int get_Durability() { }

	public GrandHeistDescription get_GrandHeistDescription() { }

	[CompilerGenerated]
	public Func<GrandHeistDescription> get_GrandHeistDescriptionFunc() { }

	public InventoryItemDescription get_ItemDescription() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemDescriptionFunc() { }

	public LootObjectCollidersDescription get_LootObjectColliders() { }

	[CompilerGenerated]
	public Func<LootObjectCollidersDescription> get_LootObjectCollidersFunc() { }

	[CompilerGenerated]
	public Func<AchievementDescription> get_StealingAchievementDescriptionFunc() { }

	[CompilerGenerated]
	public int get_TakeTime() { }

}

