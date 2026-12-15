namespace Game.Global.CustomizeScene;

public class CustomizeSceneCharacterZoomViewUpdater : IUpdater
{
	private readonly CustomizeSceneCharacterZoomView<T> _view; //Field offset: 0x0
	private readonly ZoomModel _zoomModel; //Field offset: 0x0
	private readonly Func<T> _getCameraType; //Field offset: 0x0
	private readonly EqualityComparer<T> _comparer; //Field offset: 0x0
	private T _cameraType; //Field offset: 0x0

	public CustomizeSceneCharacterZoomViewUpdater`1(CustomizeSceneCharacterZoomView<T> view, ZoomModel zoomModel, Func<T> getCameraType) { }

	public override void Update() { }

}

