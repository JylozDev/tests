namespace Models.Models.VigilantNpc;

public class VigilantNpcModel
{
	private const int _emptyId = -1; //Field offset: 0x0
	private readonly IPrimitiveData<VigilantNpcStateDescription> _state; //Field offset: 0x10
	private readonly IPrimitiveData<Int32> _progress; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _callTs; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <ZoneTriggerBodies>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private PhysicsBodyId <BodyId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private long <CallCooldownTs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private long <EndAlarmTs>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly LocationNpcDescription <LocationNpcDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly LocationVigilantNpcDescription <Description>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IEventsSet<Int32> <CriminalIds>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <HasCopsInsideZone>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private int <CallCharacterInitiator>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private readonly ShotEventsModel <ShotEvents>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ShotEventsModel <MeleeHitEvents>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly CashWithdrawalEventModel <CashWithdrawalEventToggle>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private long <HandsUpEndTs>k__BackingField; //Field offset: 0x80

	public PhysicsBodyId BodyId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public private int CallCharacterInitiator
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public long CallCooldownTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public long CallEndTs
	{
		 get { } //Length: 70
		 set { } //Length: 117
	}

	public CashWithdrawalEventModel CashWithdrawalEventToggle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IEventsSet<Int32> CriminalIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationVigilantNpcDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long EndAlarmTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public private long HandsUpEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool HasCopsInsideZone
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool HasCriminalsInsideZone
	{
		 get { } //Length: 76
	}

	public LocationNpcDescription LocationNpcDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShotEventsModel MeleeHitEvents
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public VigilantNpcStateDescription State
	{
		 get { } //Length: 70
		 set { } //Length: 227
	}

	public HashSet<PhysicsBodyId> ZoneTriggerBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VigilantNpcModel(VigilantNpcData data, LocationNpcDescription locationNpcDescription, ShotEventsModel shotEvents, ShotEventsModel meleeHitEvents) { }

	[CompilerGenerated]
	public PhysicsBodyId get_BodyId() { }

	[CompilerGenerated]
	public int get_CallCharacterInitiator() { }

	[CompilerGenerated]
	public long get_CallCooldownTs() { }

	public long get_CallEndTs() { }

	[CompilerGenerated]
	public CashWithdrawalEventModel get_CashWithdrawalEventToggle() { }

	[CompilerGenerated]
	public IEventsSet<Int32> get_CriminalIds() { }

	[CompilerGenerated]
	public LocationVigilantNpcDescription get_Description() { }

	[CompilerGenerated]
	public long get_EndAlarmTs() { }

	[CompilerGenerated]
	public long get_HandsUpEndTs() { }

	[CompilerGenerated]
	public bool get_HasCopsInsideZone() { }

	public bool get_HasCriminalsInsideZone() { }

	[CompilerGenerated]
	public LocationNpcDescription get_LocationNpcDescription() { }

	[CompilerGenerated]
	public ShotEventsModel get_MeleeHitEvents() { }

	public int get_Progress() { }

	[CompilerGenerated]
	public ShotEventsModel get_ShotEvents() { }

	public VigilantNpcStateDescription get_State() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_ZoneTriggerBodies() { }

	public void HandsUp(long endTs) { }

	[CompilerGenerated]
	public void set_BodyId(PhysicsBodyId value) { }

	[CompilerGenerated]
	private void set_CallCharacterInitiator(int value) { }

	[CompilerGenerated]
	public void set_CallCooldownTs(long value) { }

	public void set_CallEndTs(long value) { }

	[CompilerGenerated]
	public void set_EndAlarmTs(long value) { }

	[CompilerGenerated]
	private void set_HandsUpEndTs(long value) { }

	[CompilerGenerated]
	public void set_HasCopsInsideZone(bool value) { }

	public void set_Progress(int value) { }

	public void set_State(VigilantNpcStateDescription value) { }

	public void SetDead() { }

	public void SetDefaultState() { }

	public void StartCall(int callCharacterInitiator) { }

	public void StopCall() { }

}

