namespace Game.Battle.ClanBattle.ClanProtectingInfo;

public class ClanProtectingInfoDialogInputHandler : IInputHandler
{
	private readonly ClanProtectingInfoDialogModel _dialogModel; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x18

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ClanProtectingInfoDialogInputHandler(ClanProtectingInfoDialogModel dialogModel, GlobalModel globalModel, InputActions inputActions, ClanProtectingInfoDialogView dialogView, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, TriggerMode scheduleTooltipTriggerMode, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	private void CloseDialog() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

}

