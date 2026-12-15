namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeSmokescreenAffectPlayerModelUpdater : UpdaterPoolItem, IUpdater
{
	private const float _secondsToMilliseconds = 1000; //Field offset: 0x0
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private GrenadeDataInterpolationModel _dataInterpolation; //Field offset: 0x28
	private GrenadeDescription _grenadeDescription; //Field offset: 0x30
	private GrenadeViewDescriptions _viewDescriptions; //Field offset: 0x38
	private GrenadeViewDescription _viewDescription; //Field offset: 0x40
	private IMovementModel _grenadePosition; //Field offset: 0x48
	private INow _now; //Field offset: 0x50
	private float _grenadeRadiusSqr; //Field offset: 0x58
	private float _grenadeRadiusOuterSqr; //Field offset: 0x5C
	private IReadOnlyDictionary<Int32, BattleCharacterEntityView> _characterViews; //Field offset: 0x60
	private bool _isTriggered; //Field offset: 0x68
	private long _endTs; //Field offset: 0x70
	private long _startTs; //Field offset: 0x78

	public GrenadeSmokescreenAffectPlayerModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeSmokescreenAffectPlayerModelUpdater Init(GrenadeModel grenade, GrenadeClientModel client, IBattleEntitiesModel battleEntitiesModel, GrenadeViewDescriptions viewDescriptions, INow now, IReadOnlyDictionary<Int32, BattleCharacterEntityView> characterViews) { }

	protected virtual void OnUpdate() { }

	private float SmokeLevelByDistance(PlayerEntityModel player) { }

}

