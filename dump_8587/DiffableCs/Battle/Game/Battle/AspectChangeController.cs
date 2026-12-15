namespace Game.Battle;

public class AspectChangeController : MonoBehaviour
{
	internal struct TransformState
	{
		public Transform[] Transforms; //Field offset: 0x0
		public Vector3[] LocalPositions; //Field offset: 0x8
		public Vector3[] LocalRotations; //Field offset: 0x10

	}

	internal struct VirtualCameraState
	{
		public CinemachineVirtualCamera[] VirtualCameras; //Field offset: 0x0
		public Vector2[] LensShifts; //Field offset: 0x8

	}

	public Vector2[] Resolutions; //Field offset: 0x20
	public TransformState[] TransformStates; //Field offset: 0x28
	public VirtualCameraState[] VirtualCameraStates; //Field offset: 0x30
	private int _width; //Field offset: 0x38
	private int _height; //Field offset: 0x3C

	public AspectChangeController() { }

	private static float GetAspect(Vector2 resolution) { }

	private Single[] GetAspects() { }

	private static float GetScreenAspect() { }

	private void OnEnable() { }

	private void Update() { }

	private void UpdateAspect() { }

}

