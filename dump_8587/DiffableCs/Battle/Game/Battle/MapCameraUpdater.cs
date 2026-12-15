namespace Game.Battle;

public class MapCameraUpdater : IUpdater
{
	private const float _eps = 0,01; //Field offset: 0x0
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly MapMeshView _mapMeshView; //Field offset: 0x20
	private readonly MapConfigModel _mapConfigModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly MinimapView _minimapView; //Field offset: 0x38
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x40
	private readonly RenderTexture _renderTexture; //Field offset: 0x48
	private readonly BattleScreenView _battleScreenView; //Field offset: 0x50
	private bool _wasMinimap; //Field offset: 0x58
	private float _cameraSize; //Field offset: 0x5C
	private bool _isCameraEnabled; //Field offset: 0x60
	private float _minimapFinalZoom; //Field offset: 0x64
	private bool _inVehicle; //Field offset: 0x68

	public MapCameraUpdater(BattleModel battleModel, GlobalModel globalModel, MapMeshView mapMeshView, MapConfigModel mapConfigModel, IBattleEntitiesModel battleEntitiesModel, MinimapView minimapView, RenderTexture renderTexture, PlayerRotationInputModel playerRotationInput, BattleScreenView battleScreenView, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__15_0() { }

	public override void Update() { }

	private void UpdateEnabled(PlayerEntityModel player) { }

	private void UpdateMinimapPosition(PlayerEntityModel player) { }

	private void UpdateMinimapRotation() { }

	private void UpdateMinimapZoom() { }

	private void UpdateMinimapZoomSize(PlayerEntityModel player) { }

	private void UpdateRenderConfig() { }

}

