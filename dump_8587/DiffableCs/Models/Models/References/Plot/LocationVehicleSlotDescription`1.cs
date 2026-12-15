namespace Models.References.Plot;

public class LocationVehicleSlotDescription
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly T <SlotDescription>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly float <InitialDirtyLevel>k__BackingField; //Field offset: 0x0

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public float InitialDirtyLevel
	{
		[CompilerGenerated]
		 get { } //Length: 6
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

	public T SlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationVehicleSlotDescription`1(int entityId, T slotDescription, Vector3 position, Quaternion orientation, float initialDirtyLevel) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public float get_InitialDirtyLevel() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public T get_SlotDescription() { }

}

