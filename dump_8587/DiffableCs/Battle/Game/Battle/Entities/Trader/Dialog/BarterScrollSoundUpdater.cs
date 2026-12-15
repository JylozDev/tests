namespace Game.Battle.Entities.Trader.Dialog;

public class BarterScrollSoundUpdater : UpdaterPoolItem, IUpdater
{
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private RecipeScrollerModel _scrollerModel; //Field offset: 0x28

	public BarterScrollSoundUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BarterScrollSoundUpdater Init(GlobalUISoundModel uiSoundModel, RecipeScrollerModel scrollerModel) { }

	protected virtual void OnUpdate() { }

}

