namespace Game.Battle.EntityModel.Plot;

public class PlotEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly PlotModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly PlotSlotModel <PlotSlotModel>k__BackingField; //Field offset: 0x20
	public readonly ClientMoneyWorkbenchModel ClientMoneyWorkbenchModel; //Field offset: 0x28

	public PlotSlotModel PlotSlotModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotEntityModel(int id, PlotModel serverModel, PlotSlotModel plotSlotModel) { }

	[CompilerGenerated]
	public PlotSlotModel get_PlotSlotModel() { }

	[CompilerGenerated]
	public PlotModel get_ServerModel() { }

}

