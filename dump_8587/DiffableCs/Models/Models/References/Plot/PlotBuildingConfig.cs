namespace Models.References.Plot;

[BinarySerializable]
public class PlotBuildingConfig
{
	[CompilerGenerated]
	private readonly int <MaxDefensePoints>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <ChangeBuildingExpiringResource>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <ChangeFurnitureExpiringResource>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<FirstAidCabinetDescription> <BuiltInFirstAidCabinetFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<MainBuildingDescription> <StartMainBuildingFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<CompoundWallDescription> <StartCompoundWallFunc>k__BackingField; //Field offset: 0x38

	public FirstAidCabinetDescription BuiltInFirstAidCabinet
	{
		 get { } //Length: 37
	}

	public Func<FirstAidCabinetDescription> BuiltInFirstAidCabinetFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExpiringResourceDescription ChangeBuildingExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExpiringResourceDescription ChangeFurnitureExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxDefensePoints
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public CompoundWallDescription StartCompoundWall
	{
		 get { } //Length: 37
	}

	public Func<CompoundWallDescription> StartCompoundWallFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MainBuildingDescription StartMainBuilding
	{
		 get { } //Length: 37
	}

	public Func<MainBuildingDescription> StartMainBuildingFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotBuildingConfig(int maxDefensePoints, Func<FirstAidCabinetDescription> builtInFirstAidCabinetFunc, Func<MainBuildingDescription> startMainBuildingFunc, Func<CompoundWallDescription> startCompoundWallFunc, ExpiringResourceDescription changeBuildingExpiringResource, ExpiringResourceDescription changeFurnitureExpiringResource) { }

	public FirstAidCabinetDescription get_BuiltInFirstAidCabinet() { }

	[CompilerGenerated]
	public Func<FirstAidCabinetDescription> get_BuiltInFirstAidCabinetFunc() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_ChangeBuildingExpiringResource() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_ChangeFurnitureExpiringResource() { }

	[CompilerGenerated]
	public int get_MaxDefensePoints() { }

	public CompoundWallDescription get_StartCompoundWall() { }

	[CompilerGenerated]
	public Func<CompoundWallDescription> get_StartCompoundWallFunc() { }

	public MainBuildingDescription get_StartMainBuilding() { }

	[CompilerGenerated]
	public Func<MainBuildingDescription> get_StartMainBuildingFunc() { }

}

