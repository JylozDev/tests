namespace Models.ReferencesProject.Descriptions.Location;

public static class LocationReplicationGridDescriptions
{
	private static readonly Enum<LocationReplicationGridDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly LocationReplicationGridDescription <Default>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly LocationReplicationGridDescription <City>k__BackingField; //Field offset: 0x10

	public static LocationReplicationGridDescription City
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static LocationReplicationGridDescription Default
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<LocationReplicationGridDescription> Enum
	{
		 get { } //Length: 78
	}

	private static LocationReplicationGridDescriptions() { }

	[CompilerGenerated]
	public static LocationReplicationGridDescription get_City() { }

	[CompilerGenerated]
	public static LocationReplicationGridDescription get_Default() { }

	public static ReadOnlyEnum<LocationReplicationGridDescription> get_Enum() { }

	private static LocationReplicationGridDescription New(string id, ReplicationGridLayerDescription midRangeDynamic, ReplicationGridLayerDescription longRangeDynamic, ReplicationGridLayerDescription shortRangeStatic, ReplicationGridLayerDescription longRangeStatic) { }

}

