namespace Game.Realm.StreamerMode;

public class StreamerModeCaptureRealmUpdater : IUpdater
{
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x10
	private readonly GameSettingsModel _gameSettingsModel; //Field offset: 0x18
	private readonly IScreenModel[] _availableDialogs; //Field offset: 0x20
	private readonly Dictionary<IScreenModel, IChangeBufferValue`1<Boolean>> _unavailableDialogs; //Field offset: 0x28

	public StreamerModeCaptureRealmUpdater(GlobalModel globalModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	private bool IsAnyAvailableDialogVisible() { }

	private bool IsAnyUnavailableDialogVisible() { }

	private bool IsCaptureAvailable() { }

	public override void Update() { }

}

