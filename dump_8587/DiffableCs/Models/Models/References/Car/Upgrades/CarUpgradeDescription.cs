namespace Models.References.Car.Upgrades;

public abstract class CarUpgradeDescription : MyEnumItem, ICarUpgradeDescription
{
	[CompilerGenerated]
	private readonly CarUpgradesHolderTypeDescription <HolderType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x28

	public override CarUpgradesHolderTypeDescription HolderType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InventoryItemDescription Item
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected CarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, CarUpgradesHolderTypeDescription holderType) { }

	[CompilerGenerated]
	public override CarUpgradesHolderTypeDescription get_HolderType() { }

	public override InventoryItemDescription get_Item() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

}

