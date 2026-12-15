namespace Cinemachine.PostFX;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[DocumentationSorting(Level::UserRef (2))]
[ExecuteAlways]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.cinemachine@2.9/manual/CinemachineVolumeSettings.html")]
[SaveDuringPlay]
public class CinemachineVolumeSettings : CinemachineExtension
{
	internal enum FocusTrackingMode : int
	{
		None = 0,
		LookAtTarget = 1,
		FollowTarget = 2,
		CustomTarget = 3,
		Camera = 4,
	}

	private class VcamExtraState
	{
		public VolumeProfile mProfileCopy; //Field offset: 0x10

		public VcamExtraState() { }

		public void CreateProfileCopy(VolumeProfile source) { }

		public void DestroyProfileCopy() { }

	}

	public static float s_VolumePriority; //Field offset: 0x0
	private static string sVolumeOwnerName; //Field offset: 0x8
	private static List<Volume> sVolumes; //Field offset: 0x10
	[HideInInspector]
	public bool m_FocusTracksTarget; //Field offset: 0x30
	[Tooltip("If the profile has the appropriate overrides, will set the base focus distance to be the distance from the selected target to the camera.The Focus Offset field will then modify that distance.")]
	public FocusTrackingMode m_FocusTracking; //Field offset: 0x34
	[Tooltip("The target to use if Focus Tracks Target is set to Custom Target")]
	public Transform m_FocusTarget; //Field offset: 0x38
	[Tooltip("Offset from target distance, to be used with Focus Tracks Target.  Offsets the sharpest point away from the focus target.")]
	public float m_FocusOffset; //Field offset: 0x40
	[Tooltip("This profile will be applied whenever this virtual camera is live")]
	public VolumeProfile m_Profile; //Field offset: 0x48

	public bool IsValid
	{
		 get { } //Length: 147
	}

	private static CinemachineVolumeSettings() { }

	public CinemachineVolumeSettings() { }

	private static void ApplyPostFX(CinemachineBrain brain) { }

	public bool get_IsValid() { }

	private static List<Volume> GetDynamicBrainVolumes(CinemachineBrain brain, int minVolumes) { }

	[RuntimeInitializeOnLoadMethod]
	private static void InitializeModule() { }

	public void InvalidateCachedProfile() { }

	private static void OnCameraCut(CinemachineBrain brain) { }

	protected virtual void OnDestroy() { }

	protected virtual void OnEnable() { }

	protected virtual void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, Stage stage, ref CameraState state, float deltaTime) { }

}

