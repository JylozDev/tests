namespace Game.Global.Payments;

public class PaymentsModelUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <ApplyPlayerAuthorization>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PaymentsModelUpdater <>4__this; //Field offset: 0x28
		public string orderId; //Field offset: 0x30
		public bool authorized; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IPaymentsAuthorizationProvider _authorizationProvider; //Field offset: 0x10
	private readonly PaymentsModel _paymentsModel; //Field offset: 0x18
	private readonly IPaymentsProcessor _purchaseProcessor; //Field offset: 0x20

	public PaymentsModelUpdater(IPaymentsAuthorizationProvider authorizationProvider, PaymentsModel paymentsModel, IPaymentsProcessor purchaseProcessor) { }

	[AsyncStateMachine(typeof(<ApplyPlayerAuthorization>d__5))]
	private void ApplyPlayerAuthorization(string orderId, bool authorized) { }

	public override void Update() { }

}

