namespace Models.References.Location;

[BinarySerializable]
public class LocationEntersDescription
{
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationEnterGroupDescription> <CommonEnterGroups>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<OrientedPoint> <RespawnEnters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationEnterPoint> <CenterEnters>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationEnterPoint> <FirstTimeRealmBattleEnters>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationEnterGroupDescription> <SettlersEnterGroups>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32[]> <SpotsClosestBorderEnterGroupsIndexes>k__BackingField; //Field offset: 0x38

	public IReadOnlyList<LocationEnterPoint> CenterEnters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<LocationEnterGroupDescription> CommonEnterGroups
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<LocationEnterPoint> FirstTimeRealmBattleEnters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<OrientedPoint> RespawnEnters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<LocationEnterGroupDescription> SettlersEnterGroups
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32[]> SpotsClosestBorderEnterGroupsIndexes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationEntersDescription(IReadOnlyList<LocationEnterGroupDescription> commonEnterGroups, IReadOnlyList<OrientedPoint> respawnEnters, IReadOnlyList<LocationEnterPoint> centerEnters, IReadOnlyList<LocationEnterPoint> firstTimeRealmBattleEnters, IReadOnlyList<LocationEnterGroupDescription> settlersEnterGroups, IReadOnlyList<Int32[]> spotsClosestBorderEnterGroupsIndexes) { }

	[CompilerGenerated]
	public IReadOnlyList<LocationEnterPoint> get_CenterEnters() { }

	[CompilerGenerated]
	public IReadOnlyList<LocationEnterGroupDescription> get_CommonEnterGroups() { }

	[CompilerGenerated]
	public IReadOnlyList<LocationEnterPoint> get_FirstTimeRealmBattleEnters() { }

	[CompilerGenerated]
	public IReadOnlyList<OrientedPoint> get_RespawnEnters() { }

	[CompilerGenerated]
	public IReadOnlyList<LocationEnterGroupDescription> get_SettlersEnterGroups() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32[]> get_SpotsClosestBorderEnterGroupsIndexes() { }

}

