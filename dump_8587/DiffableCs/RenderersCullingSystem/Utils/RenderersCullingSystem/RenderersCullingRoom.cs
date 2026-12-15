namespace Utils.RenderersCullingSystem;

public class RenderersCullingRoom
{
	public const int NoRoomId = -1; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Matrix4x4 <CameraVolumeWorldToLocal>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[SerializeField]
	private Bounds <CameraVolumeLocalBounds>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	[SerializeField]
	private List<AkRoomPortal> <Portals>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private List<Renderer> <Renderers>k__BackingField; //Field offset: 0x78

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

	public private List<AkRoomPortal> Portals
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<Renderer> Renderers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RenderersCullingRoom(int id, Matrix4x4 cameraVolumeWorldToLocal, Bounds cameraVolumeLocalBounds, List<AkRoomPortal> portals, List<Renderer> renderers) { }

	[CompilerGenerated]
	public Bounds get_CameraVolumeLocalBounds() { }

	[CompilerGenerated]
	public Matrix4x4 get_CameraVolumeWorldToLocal() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public List<AkRoomPortal> get_Portals() { }

	[CompilerGenerated]
	public List<Renderer> get_Renderers() { }

	public RenderersCullingRoom Rebase(Matrix4x4 newSpaceToCurrentSpace) { }

	[CompilerGenerated]
	private void set_CameraVolumeLocalBounds(Bounds value) { }

	[CompilerGenerated]
	private void set_CameraVolumeWorldToLocal(Matrix4x4 value) { }

	[CompilerGenerated]
	private void set_Id(int value) { }

	[CompilerGenerated]
	private void set_Portals(List<AkRoomPortal> value) { }

	[CompilerGenerated]
	private void set_Renderers(List<Renderer> value) { }

}

