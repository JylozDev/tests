namespace Models.References.Builder;

public class LocationPlotConstructionSlotDescription
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x20

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationPlotConstructionSlotDescription(int entityId, Vector3 position, Quaternion orientation) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

}

