namespace Game.Battle;

public class FullscreenMapCameraUpdater : IUpdater
{
	private const float _eps = 0,001; //Field offset: 0x0
	private readonly MapMeshView _mapMeshView; //Field offset: 0x10
	private readonly MapConfigModel _mapConfigModel; //Field offset: 0x18
	private float _cameraSize; //Field offset: 0x20

	public FullscreenMapCameraUpdater(MapMeshView mapMeshView, MapConfigModel mapConfigModel) { }

	public override void Update() { }

	private void UpdateFullscreenPosition() { }

	private void UpdateFullscreenZoom() { }

}

