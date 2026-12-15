namespace Models.Models.Grenade;

public class GrenadeModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly GrenadeDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly GrenadeInitializeModel <Initialize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly GrenadeDestroyModel <Destroy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly GrenadeTransformModel <Transform>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly VelocityModel <SourceVelocity>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <SourceTs>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly GrenadeFlyPhysicsModel <FlyPhysics>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <TriggerTimerEndTs>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly GrenadeTriggerModel <Trigger>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <PeriodsCounter>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <RemoveTs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly GrenadeOwnerModel <Owner>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ITimelineDataModel<GrenadeTimelineData> <TimelineData>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TimelineSnapshotsData<GrenadeTimelineData> <Snapshots>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly TimelineExtrapolationsData<GrenadeTimelineData> <Extrapolation>k__BackingField; //Field offset: 0x88

	public GrenadeDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrenadeDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimelineExtrapolationsData<GrenadeTimelineData> Extrapolation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GrenadeFlyPhysicsModel FlyPhysics
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public GrenadeInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrenadeOwnerModel Owner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> PeriodsCounter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> RemoveTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimelineSnapshotsData<GrenadeTimelineData> Snapshots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> SourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VelocityModel SourceVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITimelineDataModel<GrenadeTimelineData> TimelineData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrenadeTransformModel Transform
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrenadeTriggerModel Trigger
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> TriggerTimerEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrenadeModel(int id, GrenadeData data, TimelineSnapshotsData<GrenadeTimelineData> timelineSnapshotsData, TimelineExtrapolationsData<GrenadeTimelineData> timelineExtrapolationsData) { }

	[CompilerGenerated]
	public GrenadeDescription get_Description() { }

	[CompilerGenerated]
	public GrenadeDestroyModel get_Destroy() { }

	[CompilerGenerated]
	public TimelineExtrapolationsData<GrenadeTimelineData> get_Extrapolation() { }

	[CompilerGenerated]
	public GrenadeFlyPhysicsModel get_FlyPhysics() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public GrenadeInitializeModel get_Initialize() { }

	[CompilerGenerated]
	public GrenadeOwnerModel get_Owner() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_PeriodsCounter() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_RemoveTs() { }

	[CompilerGenerated]
	public TimelineSnapshotsData<GrenadeTimelineData> get_Snapshots() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_SourceTs() { }

	[CompilerGenerated]
	public VelocityModel get_SourceVelocity() { }

	[CompilerGenerated]
	public ITimelineDataModel<GrenadeTimelineData> get_TimelineData() { }

	[CompilerGenerated]
	public GrenadeTransformModel get_Transform() { }

	[CompilerGenerated]
	public GrenadeTriggerModel get_Trigger() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_TriggerTimerEndTs() { }

}

