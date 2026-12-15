namespace Game.Battle.Map;

public class MapConfigModel
{
	private readonly MapDialogModel _mapDialogModel; //Field offset: 0x10
	public readonly MapConfigVariance FullScreen; //Field offset: 0x18
	public readonly MapConfigVariance Minimap; //Field offset: 0x20
	public readonly MapModel MapModel; //Field offset: 0x28

	public MapConfigVariance Config
	{
		 get { } //Length: 42
	}

	public IMapMarkerModel InfoModel
	{
		 get { } //Length: 27
	}

	public bool IsMinimap
	{
		 get { } //Length: 30
	}

	public MapConfigModel(MapDialogModel mapDialogModel) { }

	public MapConfigVariance get_Config() { }

	public IMapMarkerModel get_InfoModel() { }

	public bool get_IsMinimap() { }

}

