namespace Game.Battle.UiUpdater.RadarShowingCopCars;

public class RadarShowingCopCarsUpdater : IUpdater
{
	private const float ScaleZ = 1; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly CachedLoadedComponentContent<RadarShowingCopCarsView> _viewTemplate; //Field offset: 0x18
	private readonly Transform _parent; //Field offset: 0x20
	private readonly float _radarShowingCopCarsXyScale; //Field offset: 0x28
	private readonly float _priority; //Field offset: 0x2C
	private readonly MinimapRenderersModel _renderersModel; //Field offset: 0x30
	private IDisposableContent<RadarShowingCopCarsView> _disposableContent; //Field offset: 0x38
	private Renderer _renderer; //Field offset: 0x40
	private bool _isInsideVehicle; //Field offset: 0x48
	private bool _hasRadioInCar; //Field offset: 0x49

	public RadarShowingCopCarsUpdater(IBattleEntitiesModel battleEntitiesModel, CachedLoadedComponentContent<RadarShowingCopCarsView> viewTemplate, Transform parent, float radarShowingCopCarsXyScale, float priority, MinimapRenderersModel renderersModel, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

