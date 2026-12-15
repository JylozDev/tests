namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterSlotDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<HelicopterDescription> <DefaultHelicopterFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<HelicopterTrunkDescription> <TrunkFunc>k__BackingField; //Field offset: 0x30

	public HelicopterDescription DefaultHelicopter
	{
		 get { } //Length: 37
	}

	public Func<HelicopterDescription> DefaultHelicopterFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasTrunk
	{
		 get { } //Length: 49
	}

	public InventoryItemDescription InventoryItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterTrunkDescription Trunk
	{
		 get { } //Length: 37
	}

	public Func<HelicopterTrunkDescription> TrunkFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterSlotDescription(string id, int index, Func<HelicopterDescription> defaultHelicopterFunc, Func<InventoryItemDescription> inventoryItemFunc, Func<HelicopterTrunkDescription> trunkFunc) { }

	public HelicopterDescription get_DefaultHelicopter() { }

	[CompilerGenerated]
	public Func<HelicopterDescription> get_DefaultHelicopterFunc() { }

	public bool get_HasTrunk() { }

	public InventoryItemDescription get_InventoryItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	public HelicopterTrunkDescription get_Trunk() { }

	[CompilerGenerated]
	public Func<HelicopterTrunkDescription> get_TrunkFunc() { }

}

