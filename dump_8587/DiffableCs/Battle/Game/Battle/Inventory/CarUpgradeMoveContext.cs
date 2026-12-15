namespace Game.Battle.Inventory;

public class CarUpgradeMoveContext : IItemMoveContext
{
	private readonly CarUpgradesSlotsModel _carUpgradesSlotsModel; //Field offset: 0x10
	private readonly DummyInventoryItemModel _dummyInventoryModel; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <SlotIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CarUpgradeType <UpgradeType>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <CarEntityId>k__BackingField; //Field offset: 0x28

	public override int Ammo
	{
		 get { } //Length: 3
	}

	public int CarEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[CanBeNull]
	public CarUpgradeDescription CarUpgradeDescription
	{
		 get { } //Length: 40
	}

	public override int Count
	{
		 get { } //Length: 6
	}

	public override int CumulativePoints
	{
		 get { } //Length: 3
	}

	public override int Durability
	{
		 get { } //Length: 3
	}

	[CanBeNull]
	public override IInventoryItemModel ItemModel
	{
		 get { } //Length: 97
	}

	public override IRevealContainerModel RevealContainerModel
	{
		 get { } //Length: 137
	}

	public override bool Revealed
	{
		 get { } //Length: 3
	}

	public int SlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CarUpgradeType UpgradeType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CarUpgradeMoveContext(CarUpgradesSlotsModel carUpgradesSlotsModel, CarUpgradeType upgradeType, int slotIndex, int carEntityId) { }

	public override int get_Ammo() { }

	[CompilerGenerated]
	public int get_CarEntityId() { }

	public CarUpgradeDescription get_CarUpgradeDescription() { }

	public override int get_Count() { }

	public override int get_CumulativePoints() { }

	public override int get_Durability() { }

	public override IInventoryItemModel get_ItemModel() { }

	public override IRevealContainerModel get_RevealContainerModel() { }

	public override bool get_Revealed() { }

	[CompilerGenerated]
	public int get_SlotIndex() { }

	[CompilerGenerated]
	public CarUpgradeType get_UpgradeType() { }

}

