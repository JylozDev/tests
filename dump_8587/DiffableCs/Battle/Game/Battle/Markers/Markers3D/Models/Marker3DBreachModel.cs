namespace Game.Battle.Markers.Markers3D.Models;

public sealed class Marker3DBreachModel : Marker3DModel
{
	[CompilerGenerated]
	private readonly FlagComponent <IsVehicle>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly FlagComponent <IsPlayerInsideVehicle>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TimerComponent <Timer>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TargetColliderComponent <TargetCollider>k__BackingField; //Field offset: 0x38

	public FlagComponent IsPlayerInsideVehicle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FlagComponent IsVehicle
	{
		[CompilerGenerated]
		 get { } //Length: 5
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
	}

	public Marker3DBreachModel(MapMarkerType markerType, Vector3 position, bool isVehicle, long endTs, HashSet<Collider> targetColliders) { }

	[CompilerGenerated]
	public FlagComponent get_IsPlayerInsideVehicle() { }

	[CompilerGenerated]
	public FlagComponent get_IsVehicle() { }

	[CompilerGenerated]
	public TargetColliderComponent get_TargetCollider() { }

	[CompilerGenerated]
	public TimerComponent get_Timer() { }

}

