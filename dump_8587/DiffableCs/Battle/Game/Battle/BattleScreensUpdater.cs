namespace Game.Battle;

public class BattleScreensUpdater : UpdaterPoolItem, IUpdater
{
	private BattleModel _battleModel; //Field offset: 0x20
	private List<IUpdater> _updaters; //Field offset: 0x28

	public BattleScreensUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BattleScreensUpdater Init(BattleModel battleModel, List<IUpdater> updaters) { }

	protected virtual void OnUpdate() { }

}

