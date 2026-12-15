namespace Models.Models.PlotHelicopterGarage;

public class PlotHelicopterGarageModel
{
	private readonly Dictionary<PlotHelicopterSlotDescription, PlotHelicopterModel> _helicopters; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DescriptionModel<LocationGarageDescription`1<PlotHelicopterSlotDescription>> <DescriptionModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly PlotHelicopterGarageInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly PlotHelicopterGarageDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x28

	public DescriptionModel<LocationGarageDescription`1<PlotHelicopterSlotDescription>> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotHelicopterGarageDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<PlotHelicopterSlotDescription, PlotHelicopterModel> Helicopters
	{
		 get { } //Length: 5
	}

	public PlotHelicopterGarageInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotHelicopterGarageModel(ReferenceMapData<PlotHelicopterSlotDescription, PlotHelicopterData> helicoptersData) { }

	[CompilerGenerated]
	public DescriptionModel<LocationGarageDescription`1<PlotHelicopterSlotDescription>> get_DescriptionModel() { }

	[CompilerGenerated]
	public PlotHelicopterGarageDestroyModel get_DestroyModel() { }

	public IReadOnlyDictionary<PlotHelicopterSlotDescription, PlotHelicopterModel> get_Helicopters() { }

	[CompilerGenerated]
	public PlotHelicopterGarageInitializeModel get_InitializeModel() { }

}

