namespace Game.Global.Mail.Updaters;

public class MailInputHandler : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public MailInputHandler <>4__this; //Field offset: 0x10
		public int mailId; //Field offset: 0x18

		public <>c__DisplayClass17_0() { }

		internal bool <OnRemoveButtonClicked>b__1() { }

		internal void <OnRemoveButtonClicked>g__OnButtonClick|0() { }

	}

	[CompilerGenerated]
	private struct <ClaimMail>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ClaimIssues> <>t__builder; //Field offset: 0x8
		public MailModel mail; //Field offset: 0x20
		public MailInputHandler <>4__this; //Field offset: 0x28
		private ClaimIssues <issues>5__2; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnClaimButtonClicked>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MailInputHandler <>4__this; //Field offset: 0x28
		private TaskAwaiter<ClaimIssues> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RemoveMails>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MailInputHandler <>4__this; //Field offset: 0x28
		public List<Int32> mailIds; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Flags]
	private enum ClaimIssues : int
	{
		None = 0,
		BlockedByLocation = 1,
		NotEnoughSpace = 2,
		RequestFailed = 4,
		NeedBankAccount = 8,
	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly MailDialogModel _model; //Field offset: 0x18
	private readonly MailboxModel _mailboxModel; //Field offset: 0x20
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x28
	private readonly IRoomConnection _roomConnection; //Field offset: 0x30
	private readonly IMailClaimAttachmentsStrategy _claimAttachmentsStrategy; //Field offset: 0x38
	private readonly MailAttachmentOwnedSkins _ownedSkins; //Field offset: 0x40
	private readonly CoinsAccessModel _coinsAccessModel; //Field offset: 0x48
	private readonly BattleActions _actions; //Field offset: 0x50
	private bool _isInProgress; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x60

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public MailInputHandler(GlobalModel globalModel, MailDialogModel model, MailDialogView view, ClickableItemsModel<Int32> clickableItemsModel, BattleActions actions, MailboxModel mailboxModel, GlobalScreenContent globalScreenContent, MailAttachmentOwnedSkins ownedSkins, CoinsAccessModel coinsAccessModel, IRoomConnection roomConnection, IMailClaimAttachmentsStrategy claimAttachmentsStrategy, PointerButtonsItemModel tooltipItemsModel, TooltipModel tooltipModel) { }

	[AsyncStateMachine(typeof(<ClaimMail>d__15))]
	private Task<ClaimIssues> ClaimMail(MailModel mail) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	[AsyncStateMachine(typeof(<OnClaimButtonClicked>d__14))]
	private void OnClaimButtonClicked() { }

	private void OnDeleteReadMailButtonClicked() { }

	private void OnExitButtonClicked() { }

	private void OnMailClicked(int mailId) { }

	private void OnRemoveButtonClicked() { }

	[AsyncStateMachine(typeof(<RemoveMails>d__19))]
	private void RemoveMails(List<Int32> mailIds) { }

	private void ShowClaimIssuesNotifications(ClaimIssues issues) { }

}

