namespace Game.Battle.EntityModel.Debt;

public class DebtTargetActions
{
	[CompilerGenerated]
	private struct <Pay>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public DebtTargetActions <>4__this; //Field offset: 0x28
		private PayDebtMessage <message>5__2; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly IRoomConnection _roomConnection; //Field offset: 0x18
	private readonly NotificationError _notificationError; //Field offset: 0x20
	private readonly int _debtCollectorEntityId; //Field offset: 0x28
	private bool _isRequesting; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly TargetAction <PayAction>k__BackingField; //Field offset: 0x30

	public TargetAction PayAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DebtTargetActions(GlobalModel globalModel, IRoomConnection roomConnection, BattleScreenContent battleScreenContent, int debtCollectorEntityId) { }

	[CompilerGenerated]
	public TargetAction get_PayAction() { }

	private void MarkRewardSkinsAsNewlyUnlocked() { }

	[AsyncStateMachine(typeof(<Pay>d__9))]
	private void Pay() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

