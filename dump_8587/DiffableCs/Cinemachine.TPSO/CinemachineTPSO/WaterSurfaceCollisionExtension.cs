namespace CinemachineTPSO;

public class WaterSurfaceCollisionExtension : CinemachineExtension
{
	private readonly Collider[] _overlapResults; //Field offset: 0x30

	public WaterSurfaceCollisionExtension() { }

	protected virtual void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, Stage stage, ref CameraState state, float deltaTime) { }

}

