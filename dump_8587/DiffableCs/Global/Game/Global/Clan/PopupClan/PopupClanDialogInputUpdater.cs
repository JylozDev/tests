namespace Game.Global.Clan.PopupClan;

public class PopupClanDialogInputUpdater : IInputHandler
{
	private readonly LocalizedString _needBankAccountNotify; //Field offset: 0x10
	private readonly PopupClanDialogModel _dialogModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly CoinsAccessModel _coinsAccessModel; //Field offset: 0x28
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

	public PopupClanDialogInputUpdater(PopupClanDialogView dialogView, InputActions inputActions, PopupClanDialogModel dialogModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, CoinsAccessModel coinsAccessModel) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnClose() { }

	private void OnCreate() { }

	private void OnJoin() { }

}

