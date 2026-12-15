namespace Game.ReconnectScreen;

public class ReconnectInputActionsUpdater : IInputHandler
{
	private readonly IScreenModel _dialogModel; //Field offset: 0x10
	private readonly ConnectionState _connectionState; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly ConnectGameLoggerModel _connectGameLoggerModel; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x30

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ReconnectInputActionsUpdater(IScreenModel dialogModel, ReconnectScreenView reconnectScreenView, ConnectionState connectionState, UIActions actions, GlobalUISoundModel uiSoundModel, ConnectGameLoggerModel connectGameLoggerModel) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnReconnectButtonClicked() { }

	private void Reconnect() { }

}

