namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeEntityModelUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public GrenadeEntityModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeEntityModelUpdater Init(GrenadeEntityModel entityModel, TimeModel time, BattleModel battleModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, GrenadeViewDescriptions grenadeViewDescriptions, IReadOnlyDictionary<Int32, BattleCharacterEntityView> characterViews, UpdaterPool updaterPool, RegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

