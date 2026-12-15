namespace Game.Realm.ConquestSector.Updater;

public class ConquestSectorDialogInputHandler : IInputHandler
{
	private readonly ConquestSectorDialogModel _model; //Field offset: 0x10
	private readonly ConquestSectorDialogView _view; //Field offset: 0x18
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x30
	private readonly IUpdater _clanBetClickUpdater; //Field offset: 0x38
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

	public ConquestSectorDialogInputHandler(ConquestSectorDialogModel model, GlobalModel globalModel, IRoomConnections roomConnections, ConquestSectorDialogView view, InputActions inputActions, GlobalScreenContent globalScreenContent, TriggerMode scheduleTooltipTriggerMode, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	private void CloseDialog() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnConquestClick() { }

}

