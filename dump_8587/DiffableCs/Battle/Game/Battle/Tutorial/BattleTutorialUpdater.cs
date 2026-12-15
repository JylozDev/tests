namespace Game.Battle.Tutorial;

public class BattleTutorialUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x20
	private readonly BattleModeDescription _battleMode; //Field offset: 0x28
	private readonly TargetSubsystemFilters _targetSubsystemFilters; //Field offset: 0x30
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x38
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x40
	private readonly QuestTutorialView _questTutorialView; //Field offset: 0x48
	private readonly BecomeRobberPanelView _becomeRobberPanelView; //Field offset: 0x50
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x58
	private readonly LocalizationKeys _battleLocalizationKeys; //Field offset: 0x60
	private readonly Dictionary<Int32, VehicleEntityView> _vehicleEntityViews; //Field offset: 0x68
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x70
	private IUpdater[] _updaters; //Field offset: 0x78
	private bool _isInitialized; //Field offset: 0x80

	public BattleTutorialUpdater(GlobalModel globalModel, BattleModel battleModel, IRoomConnection battleRoomConnection, BattleModeDescription battleMode, TargetSubsystemFilters targetSubsystemFilters, LocationScreenViewModel locationScreenViewModel, GlobalScreenContent globalScreenContent, QuestTutorialView questTutorialView, BecomeRobberPanelView becomeRobberPanelView, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys battleLocalizationKeys, Dictionary<Int32, VehicleEntityView> vehicleEntityViews, IRegisterDisposable registerDisposable) { }

	private void Initialize() { }

	public override void Update() { }

}

