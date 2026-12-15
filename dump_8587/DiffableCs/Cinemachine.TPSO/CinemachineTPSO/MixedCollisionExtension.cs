namespace CinemachineTPSO;

public class MixedCollisionExtension : CinemachineExtension
{
	private const float _scaleTipSphereCoef = 1,05; //Field offset: 0x0
	[SerializeField]
	private Stage _stage; //Field offset: 0x30
	[Range(0, 1)]
	[SerializeField]
	private float _cameraRadius; //Field offset: 0x34
	[SerializeField]
	private LayerMask _cameraCollisionFilter; //Field offset: 0x38
	[SerializeField]
	[TagField]
	private string _ignoreTag; //Field offset: 0x40

	public MixedCollisionExtension() { }

	protected virtual void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, Stage stage, ref CameraState state, float deltaTime) { }

	private Vector3 ResolveCollisions(Vector3 root, Vector3 tip, float cameraRadius) { }

	private bool ShouldWorkForCam(CinemachineVirtualCameraBase vcam) { }

	private bool TryGetFollowPosition(CinemachineVirtualCameraBase vcam, out Vector3 position) { }

}

