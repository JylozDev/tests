namespace Models.Models.Camera;

public class CameraModel
{
	private readonly IPrimitiveData<Boolean> _isBroken; //Field offset: 0x10
	private readonly IPrimitiveData<Int32> _progress; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _alarmTs; //Field offset: 0x20
	[CompilerGenerated]
	private readonly LocationCameraDescription <Description>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ShotEventsModel <ShotEvents>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <ZoneTriggerBodies>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <AlarmInitiatorEntityId>k__BackingField; //Field offset: 0x40

	public int AlarmInitiatorEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long AlarmTs
	{
		 get { } //Length: 70
		 set { } //Length: 117
	}

	public LocationCameraDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBroken
	{
		 get { } //Length: 70
		 set { } //Length: 118
	}

	public int Progress
	{
		 get { } //Length: 70
		 set { } //Length: 115
	}

	public ShotEventsModel ShotEvents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> ZoneTriggerBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CameraModel(CameraData data, LocationCameraDescription description, ShotEventsModel shotEvents) { }

	[CompilerGenerated]
	public int get_AlarmInitiatorEntityId() { }

	public long get_AlarmTs() { }

	[CompilerGenerated]
	public LocationCameraDescription get_Description() { }

	public bool get_IsBroken() { }

	public int get_Progress() { }

	[CompilerGenerated]
	public ShotEventsModel get_ShotEvents() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_ZoneTriggerBodies() { }

	public void Reset() { }

	[CompilerGenerated]
	public void set_AlarmInitiatorEntityId(int value) { }

	public void set_AlarmTs(long value) { }

	public void set_IsBroken(bool value) { }

	public void set_Progress(int value) { }

}

