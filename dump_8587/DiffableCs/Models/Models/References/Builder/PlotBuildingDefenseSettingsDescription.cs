namespace Models.References.Builder;

[BinarySerializable]
public class PlotBuildingDefenseSettingsDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <CanBeRaided>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<DefenseBlockDescription> <DefenseBlockFunc>k__BackingField; //Field offset: 0x28

	public bool CanBeRaided
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockDescription DefenseBlock
	{
		 get { } //Length: 37
	}

	public Func<DefenseBlockDescription> DefenseBlockFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotBuildingDefenseSettingsDescription(string id, int index, bool canBeRaided, Func<DefenseBlockDescription> defenseBlockFunc) { }

	[CompilerGenerated]
	public bool get_CanBeRaided() { }

	public DefenseBlockDescription get_DefenseBlock() { }

	[CompilerGenerated]
	public Func<DefenseBlockDescription> get_DefenseBlockFunc() { }

}

