namespace Game.Battle.Builder;

public class BuilderSlotsUpdater : UpdaterPoolItem, IUpdater
{
	private BuilderSlotsModel _builderSlotsModel; //Field offset: 0x20

	public BuilderSlotsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuilderSlotsUpdater Init(BuilderSlotsModel builderSlotsModel) { }

	protected virtual void OnUpdate() { }

}

