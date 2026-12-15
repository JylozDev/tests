namespace Game.Global.CustomizeScene;

public class CustomizeSceneCharacterZoomSoundUpdater : IUpdater
{
	private const float _characterZoomDiff = 0,5; //Field offset: 0x0
	private readonly ZoomModel _zoomModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly Single[] _characterLastZooms; //Field offset: 0x20
	private int _characterZoomIndex; //Field offset: 0x28

	public CustomizeSceneCharacterZoomSoundUpdater(ZoomModel zoomModel, GlobalUISoundModel uiSoundModel) { }

	public override void Update() { }

}

