namespace Game.Battle.HitBoxes;

public class HitBoxesUpdater : IUpdater
{
	private const int _battleCharacterStartCapacity = 32; //Field offset: 0x0
	private const long _tickPeriod = 50; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly ContentCacheModel _contentCache; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x28
	private readonly BattleModeDescription _battleMode; //Field offset: 0x30
	private BattleCharacterModel[] _battleCharacterModels; //Field offset: 0x38
	private Int64[] _battleCharactersNow; //Field offset: 0x40
	private readonly HitBoxCharactersData _hitBoxCharactersData; //Field offset: 0x48
	private long _oldSimulatedTickIndex; //Field offset: 0x50

	public HitBoxesUpdater(IBattleEntitiesModel battleEntitiesModel, ContentCacheModel contentCache, TimeModel time, HitBoxesModel hitBoxesModel, BattleModeDescription battleMode) { }

	private int AddBattleCharacterModel(BattleCharacterModel battleCharacterModel, long now, int oldBattleCharactersCount) { }

	private int AddOtherBattleCharacterModels(int oldBattleCharactersCount) { }

	private int AddPlayerBattleCharacterModel(int oldBattleCharactersCount) { }

	private void CalculateHitBoxesInputData(int battleCharactersCount) { }

	private void ClearHitBoxes(HitBoxesData hitBoxesData, long tickIndex) { }

	private int GetAllBattleCharacters() { }

	private void RebuildHitBoxes(long simulatedTickIndex, float dt) { }

	private int RemoveBattleCharacterModel(int index, int oldBattleCharactersCount) { }

	private int RemoveBattleCharactersWithoutHitBoxAccess(int oldBattleCharactersCount) { }

	public override void Update() { }

	private void UpdateCharactersHitBoxes(HitBoxesData hitBoxesData, SkeletonConfig skeletonDescription, SkeletonHitBoxConfig hitBoxDescription, int battleCharactersCount) { }

	private void UpdateHitBoxesInfo(long tickIndex) { }

	private void UpdateHitBoxIdModel(int battleCharactersCount) { }

	private void UpdatePlayersHitBoxes(HitBoxesData hitBoxesData, SkeletonConfig skeletonDescription, SkeletonHitBoxConfig hitBoxDescription, float dt) { }

	private void UpdateSkeletons(SkeletonConfig skeletonDescription, int battleCharactersCount, float dt) { }

	private void UpdateVehicleHitBox(HitBoxesData hitBoxesData, PhysicsBodyId bodyId, TransformHitBoxDescription hitBoxDescription, HitBoxIdModel hitBoxIdModel, TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, Interpolation<T> interpolation, CastToPhysicsBodyData<T> castToPhysicsBodyData, VehicleTransformModel vehicleTransform) { }

	private void UpdateVehiclesHitBoxes(HitBoxesData hitBoxesData) { }

	private void UpdateVelocity(BattleCharacterModel model, float dt) { }

}

