namespace Utils.RenderersCullingSystem;

public class RenderersCullingRoomVolume
{
	[CompilerGenerated]
	[SerializeField]
	private int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Matrix4x4 <CameraVolumeWorldToLocal>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[SerializeField]
	private Bounds <CameraVolumeLocalBounds>k__BackingField; //Field offset: 0x54

	public private Bounds CameraVolumeLocalBounds
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		private set { } //Length: 18
	}

	public private Matrix4x4 CameraVolumeWorldToLocal
	{
		[CompilerGenerated]
		 get { } //Length: 35
		[CompilerGenerated]
		private set { } //Length: 32
	}

	public private int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public RenderersCullingRoomVolume(int id, Matrix4x4 cameraVolumeWorldToLocal, Bounds cameraVolumeLocalBounds) { }

	[CompilerGenerated]
	public Bounds get_CameraVolumeLocalBounds() { }

	[CompilerGenerated]
	public Matrix4x4 get_CameraVolumeWorldToLocal() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	private void set_CameraVolumeLocalBounds(Bounds value) { }

	[CompilerGenerated]
	private void set_CameraVolumeWorldToLocal(Matrix4x4 value) { }

	[CompilerGenerated]
	private void set_Id(int value) { }

}

