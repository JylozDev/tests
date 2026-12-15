namespace Game.Battle.EntityModel.PlotContainer;

public class PlotContainerInventoryEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly PlotContainerInventoryModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BusySlotsModel <BusySlotsModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ChangedSlotsInventoryModel <ChangedSlotsInventoryModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly InventoryShadowAreaModel <ShadowAreaModel>k__BackingField; //Field offset: 0x30

	public BusySlotsModel BusySlotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChangedSlotsInventoryModel ChangedSlotsInventoryModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotContainerInventoryModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryShadowAreaModel ShadowAreaModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotContainerInventoryEntityModel(int id, PlotContainerInventoryModel model) { }

	[CompilerGenerated]
	public BusySlotsModel get_BusySlotsModel() { }

	[CompilerGenerated]
	public ChangedSlotsInventoryModel get_ChangedSlotsInventoryModel() { }

	[CompilerGenerated]
	public PlotContainerInventoryModel get_ServerModel() { }

	[CompilerGenerated]
	public InventoryShadowAreaModel get_ShadowAreaModel() { }

}

