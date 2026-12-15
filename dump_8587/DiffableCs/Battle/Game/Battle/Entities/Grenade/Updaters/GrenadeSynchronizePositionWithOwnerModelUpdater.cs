namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeSynchronizePositionWithOwnerModelUpdater : UpdaterPoolItem, IUpdater
{
	private GrenadeDrawTsModel _grenadeTsModel; //Field offset: 0x20
	private GrenadeSynchronizePositionWithOwnerModel _synchronizePosition; //Field offset: 0x28
	private IReadOnlyDictionary<Int32, BattleCharacterEntityView> _characterViews; //Field offset: 0x30
	private GrenadeViewDescriptions _grenadeViewDescriptions; //Field offset: 0x38
	private TimelineSnapshotsData<GrenadeTimelineData> _snapshots; //Field offset: 0x40
	private GrenadeOwnerModel _grenadeOwner; //Field offset: 0x48
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x50
	private ICharacterSlotsModel _characterSlotsModel; //Field offset: 0x58
	private bool _isStarted; //Field offset: 0x60

	public GrenadeSynchronizePositionWithOwnerModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeSynchronizePositionWithOwnerModelUpdater Init(GrenadeModel grenade, GrenadeClientModel client, IReadOnlyDictionary<Int32, BattleCharacterEntityView> characterViews, GrenadeViewDescriptions grenadeViewDescriptions, IBattleEntitiesModel battleEntitiesModel, ICharacterSlotsModel characterSlotsModel) { }

	private bool IsCharacterInVehicle(IEntityModel entityModel) { }

	private bool IsCollisionHappened(long now, long syncEndTs, out long collisionTs) { }

	protected virtual void OnUpdate() { }

	private bool TryGetGrenadeOwnerWeaponParentPosition(long publicId, out Vector3 position) { }

}

