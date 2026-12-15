namespace IK;

public class DistancesIKView : ManualBehaviour
{
	private static readonly Plane[] _frustumPlanes; //Field offset: 0x0
	private static int _lastFrameIndex; //Field offset: 0x8
	[Range(0, 500)]
	[SerializeField]
	private float _closeDistance; //Field offset: 0x20
	[Range(0, 500)]
	[SerializeField]
	private float _mediumDistance; //Field offset: 0x24
	[SerializeField]
	private Collider _boundingCollider; //Field offset: 0x28
	[SerializeField]
	private float _minDistanceForCulling; //Field offset: 0x30
	private Camera _camera; //Field offset: 0x38
	private bool _isCameraSet; //Field offset: 0x40
	private VisibleDistance _distance; //Field offset: 0x44
	private float _closeSqr; //Field offset: 0x48
	private float _mediumSqr; //Field offset: 0x4C
	private float _minDistForCullingSqr; //Field offset: 0x50

	public VisibleDistance Distance
	{
		 get { } //Length: 4
	}

	private static DistancesIKView() { }

	public DistancesIKView() { }

	public VisibleDistance get_Distance() { }

	private VisibleDistance GetDistance() { }

	public virtual void ManualUpdate() { }

	private void OnValidate() { }

	public void SetCamera(Camera cam) { }

}

