namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterSexEntityViewUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleScreenContent _screenContent; //Field offset: 0x20
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x28
	private readonly BattleCharacterEntityModel _battleCharacterEntityModel; //Field offset: 0x30
	private readonly ParticleCollection _particleCollection; //Field offset: 0x38
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x40
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x48
	private readonly IReadOnlyDictionary<Int32, CarEntityView> _carViews; //Field offset: 0x50
	private readonly IReadOnlyDictionary<Int32, HelicopterEntityView> _helicViews; //Field offset: 0x58
	private readonly Dictionary<Int32, BattleCharacterEntityView> _characterViews; //Field offset: 0x60
	private readonly BattleModeDescription _battleMode; //Field offset: 0x68
	private readonly AimSightsUiView _aimSightsUiView; //Field offset: 0x70
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x78
	private readonly LightProbesManager _lightProbesManager; //Field offset: 0x80
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x88
	private readonly UpdaterPool _updaterPool; //Field offset: 0x90
	private readonly CharacterAnimatorControllersPools _animatorControllersPools; //Field offset: 0x98
	private readonly IRoomConnection _roomConnectionBattle; //Field offset: 0xA0
	private IDisposableContent<BattleCharacterEntityView> _viewContent; //Field offset: 0xA8
	private IUpdater _updater; //Field offset: 0xB0
	private CharacterSexDescription _wasSex; //Field offset: 0xB8
	private IRegisterDisposable _registerDisposable; //Field offset: 0xC0

	public BattleCharacterSexEntityViewUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent screenContent, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, BattleCharacterEntityModel battleCharacterEntityModel, ParticleCollection particleCollection, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, LocationScreenViewModel locationScreenViewModel, IReadOnlyDictionary<Int32, CarEntityView> carViews, CrouchStandUpModel crouchStandUpModel, IReadOnlyDictionary<Int32, HelicopterEntityView> helicViews, Dictionary<Int32, BattleCharacterEntityView> characterViews, BattleModeDescription battleMode, AimSightsUiView aimSightsUiView, UpdaterPool updaterPool, CharacterAnimatorControllersPools animatorControllersPools, IRoomConnection roomConnectionBattle) { }

	private void CreateCharacter() { }

	private void DisposeCharacterView() { }

	public override void Update() { }

}

