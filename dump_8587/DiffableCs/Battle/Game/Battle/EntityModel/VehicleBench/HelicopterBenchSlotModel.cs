namespace Game.Battle.EntityModel.VehicleBench;

public class HelicopterBenchSlotModel : IVehicleBenchSlotModel, IItemSlotModel
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly PlotHelicopterModel <PlotHelicopterModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IInventoryItemModel <InventoryItemModel>k__BackingField; //Field offset: 0x20

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public override InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 104
	}

	public override IInventoryItemModel InventoryItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsEmpty
	{
		 get { } //Length: 76
	}

	public PlotHelicopterModel PlotHelicopterModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IPlotVehicleModel PlotVehicleModel
	{
		 get { } //Length: 5
	}

	public HelicopterBenchSlotModel(int entityId, PlotHelicopterModel plotHelicopterModel) { }

	public override IItemMoveContext CreateMoveContext() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	public override InventoryItemDescription get_InventoryItemDescription() { }

	[CompilerGenerated]
	public override IInventoryItemModel get_InventoryItemModel() { }

	public override bool get_IsEmpty() { }

	[CompilerGenerated]
	public PlotHelicopterModel get_PlotHelicopterModel() { }

	public override IPlotVehicleModel get_PlotVehicleModel() { }

}

