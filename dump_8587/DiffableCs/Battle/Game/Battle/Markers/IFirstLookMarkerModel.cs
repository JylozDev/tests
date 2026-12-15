namespace Game.Battle.Markers;

public interface IFirstLookMarkerModel : IMarkerModel
{

	public bool HasSeenMarker
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public float RaycastLength
	{
		 get { } //Length: 0
	}

	public long StartTs
	{
		 get { } //Length: 0
	}

	public Vector3 TargetColliderPosition
	{
		 get { } //Length: 0
	}

	public HashSet<Collider> TargetColliders
	{
		 get { } //Length: 0
	}

	public bool UseGlowAnimation
	{
		 get { } //Length: 0
	}

	public bool get_HasSeenMarker() { }

	public float get_RaycastLength() { }

	public long get_StartTs() { }

	public Vector3 get_TargetColliderPosition() { }

	public HashSet<Collider> get_TargetColliders() { }

	public bool get_UseGlowAnimation() { }

	public void set_HasSeenMarker(bool value) { }

}

