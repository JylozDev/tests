namespace Game.Battle.EntityModel.BattleCharacter;

public class PlayerSexEntityViewUpdater : IUpdater
{
	private readonly IBattleUiView _battleUiView; //Field offset: 0x10
	private readonly ITopBattleUIView _topBattleUIView; //Field offset: 0x18
	private readonly AimPointerView _aimPointerView; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly BattleModel _battleModel; //Field offset: 0x30
	private readonly GlobalModel _globalModel; //Field offset: 0x38
	private readonly GameObject _mainEventObject; //Field offset: 0x40
	private readonly DepthOfField _depthOfField; //Field offset: 0x48
	private readonly DeviceModel _deviceModel; //Field offset: 0x50
	private readonly BattleScreenContent _screenContent; //Field offset: 0x58
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x60
	private readonly BattleScreenView _battleScreenView; //Field offset: 0x68
	private readonly UpdaterPool _updaterPool; //Field offset: 0x70
	private readonly TimeModel _time; //Field offset: 0x78
	private readonly PlayerEntityModel _playerEntityModel; //Field offset: 0x80
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x88
	private readonly ParticleCollection _particleCollection; //Field offset: 0x90
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x98
	private readonly Dictionary<Int32, CarEntityView> _carEntityViews; //Field offset: 0xA0
	private readonly Dictionary<Int32, HelicopterEntityView> _helicopterEntityViews; //Field offset: 0xA8
	private readonly Dictionary<Int32, BattleCharacterEntityView> _characterEntityViews; //Field offset: 0xB0
	private readonly Dictionary<Int32, VehicleEntityView> _vehicleCollidersViews; //Field offset: 0xB8
	private readonly AimSightsUiView _aimSightsUiView; //Field offset: 0xC0
	private readonly Vignette _vignette; //Field offset: 0xC8
	private readonly UiContainersView _uiContainersView; //Field offset: 0xD0
	private readonly IDataTickModel _dataTickModel; //Field offset: 0xD8
	private readonly CharacterAnimatorControllersPools _animatorControllersPools; //Field offset: 0xE0
	private IDisposableContent<BattleCharacterEntityView> _viewContent; //Field offset: 0xE8
	private IUpdater _updater; //Field offset: 0xF0
	private CharacterSexDescription _wasSex; //Field offset: 0xF8
	private IRegisterDisposable _registerDisposable; //Field offset: 0x100

	public PlayerSexEntityViewUpdater(IBattleUiView battleUiView, ITopBattleUIView topBattleUIView, AimPointerView aimPointerView, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, GlobalModel globalModel, GameObject mainEventObject, DepthOfField depthOfField, BattleScreenContent screenContent, GlobalScreenContent globalScreenContent, BattleScreenView battleScreenView, UpdaterPool updaterPool, TimeModel time, PlayerEntityModel playerEntityModel, IRegisterDisposable registerDisposable, ParticleCollection particleCollection, LocationScreenViewModel locationScreenViewModel, Dictionary<Int32, CarEntityView> carEntityViews, Dictionary<Int32, VehicleEntityView> vehicleCollidersViews, Dictionary<Int32, HelicopterEntityView> helicopterEntityViews, Dictionary<Int32, BattleCharacterEntityView> characterEntityViews, AimSightsUiView aimSightsUiView, Vignette vignette, UiContainersView uiContainersView, IDataTickModel dataTickModel, CharacterAnimatorControllersPools animatorControllersPools) { }

	private void CreateCharacter() { }

	private void DisposeCharacterView() { }

	public override void Update() { }

}

