namespace Game.Global.UI;

public class CopyRealmIdUpdater : UpdaterPoolItem, IUpdater
{
	private GlobalModel _globalModel; //Field offset: 0x20
	private TextLabel<LocalizedString, String, Int32> _realmIdLabel; //Field offset: 0x28
	private Text _hiddenInfoLabel; //Field offset: 0x30

	public CopyRealmIdUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CopyRealmIdUpdater Init(GlobalModel globalModel, TextLabel<LocalizedString, String, Int32> realmIdLabel, Text hiddenInfoLabel) { }

	protected virtual void OnUpdate() { }

}

