namespace Game.Battle.Markers.Markers3D.Models;

public sealed class Marker3DHoverTimerModel : Marker3DModel
{
	[CompilerGenerated]
	private readonly TimerComponent <Timer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TargetColliderComponent <TargetCollider>k__BackingField; //Field offset: 0x28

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

	public Marker3DHoverTimerModel(MapMarkerType markerType, Vector3 position, long endTs, HashSet<Collider> targetColliders) { }

	[CompilerGenerated]
	public TargetColliderComponent get_TargetCollider() { }

	[CompilerGenerated]
	public TimerComponent get_Timer() { }

}

