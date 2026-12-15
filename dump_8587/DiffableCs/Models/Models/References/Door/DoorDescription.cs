namespace Models.References.Door;

[BinarySerializable]
public class DoorDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <UnlockTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <StateChangeCooldownTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IReadOnlyList<SwingDoorPartDescription> <SwingParts>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyList<SlideDoorPartDescription> <SlideParts>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyList<DoorPartDescription> <Parts>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ReadOnlyEnum<DoorBreakableColliderDescription> <BreakableColliders>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <UnlockCumulativePoints>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly OBB <LocalOBBForOpenedForwardState>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly OBB <LocalOBBForOpenedBackwardState>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Vector3 <InteractPoint>k__BackingField; //Field offset: 0xEC
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0xF8

	public ReadOnlyEnum<DoorBreakableColliderDescription> BreakableColliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Vector3 InteractPoint
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public OBB LocalOBBForOpenedBackwardState
	{
		[CompilerGenerated]
		 get { } //Length: 69
	}

	public OBB LocalOBBForOpenedForwardState
	{
		[CompilerGenerated]
		 get { } //Length: 60
	}

	public IReadOnlyList<DoorPartDescription> Parts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<SlideDoorPartDescription> SlideParts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long StateChangeCooldownTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<SwingDoorPartDescription> SwingParts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int UnlockCumulativePoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long UnlockTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DoorDescription(string id, int index, long unlockTime, long stateChangeCooldownTime, IReadOnlyList<SwingDoorPartDescription> swingParts, IReadOnlyList<SlideDoorPartDescription> slideParts, ReadOnlyEnum<DoorBreakableColliderDescription> breakableColliders, int unlockCumulativePoints, OBB localOBBForOpenedForwardState, OBB localOBBForOpenedBackwardState, Vector3 interactPoint, InteractDescription interactDescription) { }

	[CompilerGenerated]
	public ReadOnlyEnum<DoorBreakableColliderDescription> get_BreakableColliders() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public Vector3 get_InteractPoint() { }

	[CompilerGenerated]
	public OBB get_LocalOBBForOpenedBackwardState() { }

	[CompilerGenerated]
	public OBB get_LocalOBBForOpenedForwardState() { }

	[CompilerGenerated]
	public IReadOnlyList<DoorPartDescription> get_Parts() { }

	[CompilerGenerated]
	public IReadOnlyList<SlideDoorPartDescription> get_SlideParts() { }

	[CompilerGenerated]
	public long get_StateChangeCooldownTime() { }

	[CompilerGenerated]
	public IReadOnlyList<SwingDoorPartDescription> get_SwingParts() { }

	[CompilerGenerated]
	public int get_UnlockCumulativePoints() { }

	[CompilerGenerated]
	public long get_UnlockTime() { }

}

