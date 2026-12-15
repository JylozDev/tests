namespace Models.References.Location;

[BinarySerializable]
[DefaultMember("Item")]
public class LocationReplicationGridDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly ReplicationGridLayerDescription <MidRangeDynamic>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReplicationGridLayerDescription <LongRangeDynamic>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReplicationGridLayerDescription <ShortRangeStatic>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReplicationGridLayerDescription <LongRangeStatic>k__BackingField; //Field offset: 0x38

	public ReplicationGridLayerDescription Item
	{
		 get { } //Length: 202
	}

	public ReplicationGridLayerDescription LongRangeDynamic
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReplicationGridLayerDescription LongRangeStatic
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReplicationGridLayerDescription MidRangeDynamic
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReplicationGridLayerDescription ShortRangeStatic
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationReplicationGridDescription(string id, int index, ReplicationGridLayerDescription midRangeDynamic, ReplicationGridLayerDescription longRangeDynamic, ReplicationGridLayerDescription shortRangeStatic, ReplicationGridLayerDescription longRangeStatic) { }

	public ReplicationGridLayerDescription get_Item(ReplicationGridLayer layer) { }

	[CompilerGenerated]
	public ReplicationGridLayerDescription get_LongRangeDynamic() { }

	[CompilerGenerated]
	public ReplicationGridLayerDescription get_LongRangeStatic() { }

	[CompilerGenerated]
	public ReplicationGridLayerDescription get_MidRangeDynamic() { }

	[CompilerGenerated]
	public ReplicationGridLayerDescription get_ShortRangeStatic() { }

}

