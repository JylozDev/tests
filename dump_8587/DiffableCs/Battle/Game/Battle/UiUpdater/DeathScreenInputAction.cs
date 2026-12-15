namespace Game.Battle.UiUpdater;

public class DeathScreenInputAction : IInputHandler
{
	private readonly DeathScreenView _view; //Field offset: 0x10
	private readonly InputActions _inputActions; //Field offset: 0x18
	private readonly GeneralContextActionRules _generalContextActionRules; //Field offset: 0x20
	private readonly IRoomConnections _roomConnections; //Field offset: 0x28
	private readonly DeathScreenModel _dialogModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x40

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public DeathScreenInputAction(DeathScreenView view, NetworkStatusModel networkStatusModel, BattleModel battleModel, GlobalModel globalModel, InputActions inputActions, GeneralContextActionRules generalContextActionRules, IRoomConnections roomConnections) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnAddToBlackListButton() { }

	private void OnClickContextButton() { }

	private void OnClickReportButton() { }

	private void OnRemoveFromBlackListButton() { }

	private void TryToCloseContextOnClickElsewhere() { }

}

