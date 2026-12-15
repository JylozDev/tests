namespace Game.Global.Mail.Updaters;

public class MailDialogMarkReadUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <MarkRead>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MailDialogMarkReadUpdater <>4__this; //Field offset: 0x28
		public int mailId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly MailboxModel _mailboxModel; //Field offset: 0x10
	private readonly MailDialogModel _dialogModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnection; //Field offset: 0x20
	private int _wasSelectedMailId; //Field offset: 0x28

	public MailDialogMarkReadUpdater(MailboxModel mailboxModel, MailDialogModel dialogModel, IRoomConnection roomConnection) { }

	[AsyncStateMachine(typeof(<MarkRead>d__6))]
	private void MarkRead(int mailId) { }

	public override void Update() { }

}

