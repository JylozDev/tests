namespace Models.Models.Cameras;

[DefaultMember("Item")]
public class CamerasModel
{
	private readonly ReadOnlyEnum<LocationCameraDescription> _descriptions; //Field offset: 0x10
	private readonly List<CameraModel> _models; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ShotEventsModel <ShotEvents>k__BackingField; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 60
	}

	public CameraModel Item
	{
		 get { } //Length: 81
	}

	public CameraModel Item
	{
		 get { } //Length: 88
	}

	public ShotEventsModel ShotEvents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CamerasModel(ReferenceMapData<LocationCameraDescription, CameraData> data, ReadOnlyEnum<LocationCameraDescription> descriptions) { }

	public int get_Count() { }

	public CameraModel get_Item(int index) { }

	public CameraModel get_Item(LocationCameraDescription description) { }

	[CompilerGenerated]
	public ShotEventsModel get_ShotEvents() { }

	public void Reset() { }

}

