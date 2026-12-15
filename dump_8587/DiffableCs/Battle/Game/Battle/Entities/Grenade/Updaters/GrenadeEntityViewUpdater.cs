namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeEntityViewUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public GrenadeEntityViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeEntityViewUpdater Init(GrenadeEntityModel entityModel, PhysicsSceneModel physicsSceneModel, IBattleEntitiesModel battleEntitiesModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, GrenadeView grenadeView, BattleScreenContent screenContent, GrenadeViewDescriptions grenadeViewDescriptions, GrenadeViewDescription grenadeViewDescription, TimeModel time, SoundMarkersModel soundMarkersModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

