namespace Game.Battle.Markers.Markers3D.Models;

public class Marker3DBlockRaidModel : Marker3DModel
{
	internal enum RaidMarkerType : int
	{
		RaidedTimer = 0,
		UnRaidedTimer = 1,
		UnRaidedTimerExpired = 2,
		RaidedTimerExpired = 3,
	}

	[CompilerGenerated]
	private readonly FlagComponent <IsPlayerInsideVehicle>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private TimerComponent <Timer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetColliderComponent <TargetCollider>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private RaidMarkerType <StateType>k__BackingField; //Field offset: 0x38

	public FlagComponent IsPlayerInsideVehicle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RaidMarkerType StateType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public TargetColliderComponent TargetCollider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimerComponent Timer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Marker3DBlockRaidModel(MapMarkerType markerType, RaidMarkerType stateType, Vector3 position, long endTs, HashSet<Collider> targetColliders) { }

	[CompilerGenerated]
	public FlagComponent get_IsPlayerInsideVehicle() { }

	[CompilerGenerated]
	public RaidMarkerType get_StateType() { }

	[CompilerGenerated]
	public TargetColliderComponent get_TargetCollider() { }

	[CompilerGenerated]
	public TimerComponent get_Timer() { }

	[CompilerGenerated]
	public void set_StateType(RaidMarkerType value) { }

	[CompilerGenerated]
	public void set_Timer(TimerComponent value) { }

}

