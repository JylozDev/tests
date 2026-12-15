namespace Models.References.Plot;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public class PlotDefenseBlockDescription
{
	[CompilerGenerated]
	private readonly Func<PlotBuildingDefenseSettingsDescription> <DefenseSettingsFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x28

	public PlotBuildingDefenseSettingsDescription DefenseSettings
	{
		 get { } //Length: 37
	}

	public Func<PlotBuildingDefenseSettingsDescription> DefenseSettingsFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(2)]
	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public PlotDefenseBlockDescription(Func<PlotBuildingDefenseSettingsDescription> defenseSettingsFunc, Vector3 interactPoint, InteractDescription interactDescription) { }

	public PlotBuildingDefenseSettingsDescription get_DefenseSettings() { }

	[CompilerGenerated]
	public Func<PlotBuildingDefenseSettingsDescription> get_DefenseSettingsFunc() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

}

