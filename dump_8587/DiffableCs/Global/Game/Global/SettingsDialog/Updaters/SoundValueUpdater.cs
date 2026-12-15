namespace Game.Global.SettingsDialog.Updaters;

public class SoundValueUpdater : UpdaterPoolItem, IUpdater
{
	private GameSetting _gameSetting; //Field offset: 0x20
	private GameSettingsModel _gameSettingsModel; //Field offset: 0x28
	private readonly Dictionary<IChangeBufferValue`1<Single>, Single> _bufferValues; //Field offset: 0x30
	private string _device; //Field offset: 0x38

	public SoundValueUpdater() { }

	private void Apply() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SoundValueUpdater Init(GameSetting gameSetting, GameSettingsModel gameSettingsModel) { }

	private bool IsDirty() { }

	protected virtual void OnUpdate() { }

}

