namespace Game.Global.CustomizeScene;

public class CustomizeSceneCharacterZoomToModelUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _dialogModel; //Field offset: 0x0
	private readonly CustomizeSceneCharacterZoomView<T>[] _views; //Field offset: 0x0
	private readonly ZoomModel _zoomModel; //Field offset: 0x0
	private readonly Func<T> _getCameraType; //Field offset: 0x0
	private readonly EqualityComparer<T> _comparer; //Field offset: 0x0
	private T _cameraType; //Field offset: 0x0

	public CustomizeSceneCharacterZoomToModelUpdater`1(ZoomModel zoomModel, Func<T> getCameraType, CustomizeSceneCharacterZoomView<T>[] views) { }

	private float GetDefaultZoom(T cameraType) { }

	public override void Update() { }

}

