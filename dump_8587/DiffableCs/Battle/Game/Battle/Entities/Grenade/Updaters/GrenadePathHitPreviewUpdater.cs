namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadePathHitPreviewUpdater : IUpdater
{
	private const float _scale = 0,0015; //Field offset: 0x0
	private readonly GrenadePathModel _pathModel; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18
	private readonly Transform _preview; //Field offset: 0x20
	private readonly Camera _camera; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30

	public GrenadePathHitPreviewUpdater(GrenadePathModel pathModel, BattleCameraModel cameraModel, GrenadeViewDescriptions grenadeViewDescriptions, Camera camera, IRegisterDisposable disposable) { }

	public override void Update() { }

}

