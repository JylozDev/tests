namespace CinemachineTPSO;

public class CinemachineAimingCameraFollow : Cinemachine3rdPersonFollow
{
	[Header("Rig aimed")]
	public float FieldOfViewAimed; //Field offset: 0x80
	[Header("Rig aimed 3rd person")]
	public Vector3 ShoulderOffsetAimed3stPerson; //Field offset: 0x84
	public float VerticalArmLengthAimed3stPerson; //Field offset: 0x90
	public float CameraDistanceAimed3stPerson; //Field offset: 0x94
	[Header("Rig aimed 1st person")]
	public Vector3 ShoulderOffsetAimed1stPerson; //Field offset: 0x98
	public float VerticalArmLengthAimed1stPerson; //Field offset: 0xA4
	public float CameraDistanceAimed1stPerson; //Field offset: 0xA8
	[Range(0, 1)]
	public float WeightAiming; //Field offset: 0xAC
	[Range(0, 1)]
	public float WeightAimMode; //Field offset: 0xB0
	private Vector3 _previousFollowTargetPosition; //Field offset: 0xB4
	private Vector3 _dampingCorrection; //Field offset: 0xC0
	private float _camPosCollisionCorrection; //Field offset: 0xCC
	private float _cameraDistance; //Field offset: 0xD0
	private readonly float _eps; //Field offset: 0xD4

	public float CameraDistanceAimed
	{
		 get { } //Length: 77
	}

	public Vector3 ShoulderOffsetAimed
	{
		 get { } //Length: 159
	}

	public float VerticalArmLengthAimed
	{
		 get { } //Length: 77
	}

	public CinemachineAimingCameraFollow() { }

	public float get_CameraDistanceAimed() { }

	public Vector3 get_ShoulderOffsetAimed() { }

	public float get_VerticalArmLengthAimed() { }

	public Vector3 GetCameraPosition(in Vector3 position, in Quaternion orientation, float weight, float weight2, out bool hasCollision) { }

	private static Quaternion GetHeading(Quaternion targetRot, Vector3 up) { }

	private void GetRawRigPositions(Vector3 root, Quaternion targetRot, Quaternion heading, float weight, float weight2, out Vector3 shoulder, out Vector3 hand) { }

	public virtual void MutateCameraState(ref CameraState curState, float deltaTime) { }

	private void OnValidate() { }

	private void PositionCamera(ref CameraState curState, float deltaTime) { }

}

