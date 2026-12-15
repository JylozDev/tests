namespace CinemachineTPSO;

public class MixingCamera : CinemachineVirtualCameraBase, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<CinemachineVirtualCameraBase> _cameras; //Field offset: 0xA8
	[HideInInspector]
	[SerializeField]
	private List<Single> _weights; //Field offset: 0xB0
	private readonly Dictionary<ICinemachineCamera, Int32> _indexMap; //Field offset: 0xB8
	private CameraState _state; //Field offset: 0xC0
	[CompilerGenerated]
	private Transform <LookAt>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private Transform <Follow>k__BackingField; //Field offset: 0x1B0

	public List<CinemachineVirtualCameraBase> Cameras
	{
		 get { } //Length: 8
	}

	public virtual Transform Follow
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public virtual Transform LookAt
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public virtual CameraState State
	{
		 get { } //Length: 148
	}

	public List<Single> Weights
	{
		 get { } //Length: 8
	}

	public MixingCamera() { }

	public virtual void ForceCameraPosition(Vector3 pos, Quaternion rot) { }

	public List<CinemachineVirtualCameraBase> get_Cameras() { }

	[CompilerGenerated]
	public virtual Transform get_Follow() { }

	[CompilerGenerated]
	public virtual Transform get_LookAt() { }

	public virtual CameraState get_State() { }

	public List<Single> get_Weights() { }

	public virtual void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	public virtual bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = false) { }

	public virtual void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	public virtual void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	[CompilerGenerated]
	public virtual void set_Follow(Transform value) { }

	[CompilerGenerated]
	public virtual void set_LookAt(Transform value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

