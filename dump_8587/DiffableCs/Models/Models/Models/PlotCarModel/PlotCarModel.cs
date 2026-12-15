namespace Models.Models.PlotCarModel;

public class PlotCarModel : PlotVehicleModel<PlotCarSlotDescription, CarDescription>, IPlotCarModel, IPlotVehicleModel<PlotCarSlotDescription, CarDescription>, IPlotVehicleModel
{
	[CompilerGenerated]
	private readonly PlotCarInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly PlotCarDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsHoodOpened>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly CarUpgradesSlotsModel <UpgradesSlots>k__BackingField; //Field offset: 0x78

	public override PlotCarDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override PlotCarInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IPrimitiveModel<Boolean> IsHoodOpened
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CarUpgradesSlotsModel UpgradesSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotCarModel(PlotCarData data) { }

	[CompilerGenerated]
	public override PlotCarDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public override PlotCarInitializeModel get_InitializeModel() { }

	[CompilerGenerated]
	public override IPrimitiveModel<Boolean> get_IsHoodOpened() { }

	[CompilerGenerated]
	public override CarUpgradesSlotsModel get_UpgradesSlots() { }

}

