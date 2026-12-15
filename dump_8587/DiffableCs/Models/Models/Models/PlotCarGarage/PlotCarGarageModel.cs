namespace Models.Models.PlotCarGarage;

public class PlotCarGarageModel
{
	private readonly Dictionary<PlotCarSlotDescription, IPlotCarModel> _cars; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DescriptionModel<LocationGarageDescription`1<PlotCarSlotDescription>> <DescriptionModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly PlotCarGarageInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly PlotCarGarageDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x28

	public IReadOnlyDictionary<PlotCarSlotDescription, IPlotCarModel> Cars
	{
		 get { } //Length: 5
	}

	public DescriptionModel<LocationGarageDescription`1<PlotCarSlotDescription>> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotCarGarageDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotCarGarageInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotCarGarageModel(ReferenceMapData<PlotCarSlotDescription, PlotCarData> carsData) { }

	public IReadOnlyDictionary<PlotCarSlotDescription, IPlotCarModel> get_Cars() { }

	[CompilerGenerated]
	public DescriptionModel<LocationGarageDescription`1<PlotCarSlotDescription>> get_DescriptionModel() { }

	[CompilerGenerated]
	public PlotCarGarageDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public PlotCarGarageInitializeModel get_InitializeModel() { }

}

