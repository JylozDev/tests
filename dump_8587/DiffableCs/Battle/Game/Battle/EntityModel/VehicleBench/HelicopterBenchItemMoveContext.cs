namespace Game.Battle.EntityModel.VehicleBench;

public class HelicopterBenchItemMoveContext : IItemMoveContext
{
	[CompilerGenerated]
	private readonly HelicopterBenchSlotModel <SlotModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IInventoryItemModel <ItemModel>k__BackingField; //Field offset: 0x18

	public override int Ammo
	{
		 get { } //Length: 3
	}

	public override int Count
	{
		 get { } //Length: 83
	}

	public override int CumulativePoints
	{
		 get { } //Length: 3
	}

	public override int Durability
	{
		 get { } //Length: 3
	}

	public int EntityId
	{
		 get { } //Length: 26
	}

	public override IInventoryItemModel ItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IRevealContainerModel RevealContainerModel
	{
		 get { } //Length: 137
	}

	public override bool Revealed
	{
		 get { } //Length: 3
	}

	public PlotHelicopterSlotDescription SlotDescription
	{
		 get { } //Length: 99
	}

	public HelicopterBenchSlotModel SlotModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterBenchItemMoveContext(HelicopterBenchSlotModel slotModel) { }

	public override int get_Ammo() { }

	public override int get_Count() { }

	public override int get_CumulativePoints() { }

	public override int get_Durability() { }

	public int get_EntityId() { }

	[CompilerGenerated]
	public override IInventoryItemModel get_ItemModel() { }

	public override IRevealContainerModel get_RevealContainerModel() { }

	public override bool get_Revealed() { }

	public PlotHelicopterSlotDescription get_SlotDescription() { }

	[CompilerGenerated]
	public HelicopterBenchSlotModel get_SlotModel() { }

}

