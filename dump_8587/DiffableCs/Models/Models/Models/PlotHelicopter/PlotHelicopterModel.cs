namespace Models.Models.PlotHelicopter;

public class PlotHelicopterModel : PlotVehicleModel<PlotHelicopterSlotDescription, HelicopterDescription>, IPlotVehicleModel<PlotHelicopterSlotDescription, HelicopterDescription>, IPlotVehicleModel
{
	[CompilerGenerated]
	private readonly PlotHelicopterInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly PlotHelicopterDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x68

	public PlotHelicopterDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotHelicopterInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotHelicopterModel(PlotHelicopterData data) { }

	[CompilerGenerated]
	public PlotHelicopterDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public PlotHelicopterInitializeModel get_InitializeModel() { }

}

