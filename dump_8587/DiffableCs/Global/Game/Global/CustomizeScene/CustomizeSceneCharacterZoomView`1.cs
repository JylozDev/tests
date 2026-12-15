namespace Game.Global.CustomizeScene;

public class CustomizeSceneCharacterZoomView : MonoBehaviour, ISerializationCallbackReceiver
{
	internal class CameraData
	{
		[CompilerGenerated]
		[SerializeField]
		private T <CameraType>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[SerializeField]
		private CinemachineVirtualCameraBase <ZoomIn>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[SerializeField]
		private CinemachineVirtualCameraBase <ZoomOut>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[SerializeField]
		private bool <IsDefaultZoomZoomIn>k__BackingField; //Field offset: 0x0

		public private T CameraType
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private bool IsDefaultZoomZoomIn
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private CinemachineVirtualCameraBase ZoomIn
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private CinemachineVirtualCameraBase ZoomOut
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public CameraData() { }

		[CompilerGenerated]
		public T get_CameraType() { }

		[CompilerGenerated]
		public bool get_IsDefaultZoomZoomIn() { }

		[CompilerGenerated]
		public CinemachineVirtualCameraBase get_ZoomIn() { }

		[CompilerGenerated]
		public CinemachineVirtualCameraBase get_ZoomOut() { }

		[CompilerGenerated]
		private void set_CameraType(T value) { }

		[CompilerGenerated]
		private void set_IsDefaultZoomZoomIn(bool value) { }

		[CompilerGenerated]
		private void set_ZoomIn(CinemachineVirtualCameraBase value) { }

		[CompilerGenerated]
		private void set_ZoomOut(CinemachineVirtualCameraBase value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private ZoomCamera <ZoomCamera>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private CameraData<T>[] <CamerasData>k__BackingField; //Field offset: 0x0
	private readonly Dictionary<T, CameraData<T>> _camerasData; //Field offset: 0x0

	private CameraData<T>[] CamerasData
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private ZoomCamera ZoomCamera
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CustomizeSceneCharacterZoomView`1() { }

	[CompilerGenerated]
	private CameraData<T>[] get_CamerasData() { }

	[CompilerGenerated]
	private ZoomCamera get_ZoomCamera() { }

	public float GetDefaultZoom(T cameraType) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CamerasData(CameraData<T>[] value) { }

	[CompilerGenerated]
	private void set_ZoomCamera(ZoomCamera value) { }

	public void SetCameraType(T cameraType) { }

	public bool TryGetDefaultZoom(T cameraType, out float zoom) { }

	public void ZoomTo(float weight, bool force = false) { }

}

