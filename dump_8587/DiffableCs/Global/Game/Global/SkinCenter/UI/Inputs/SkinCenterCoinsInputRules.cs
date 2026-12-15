namespace Game.Global.SkinCenter.UI.Inputs;

public class SkinCenterCoinsInputRules
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public SkinCenterCoinsInputRules <>4__this; //Field offset: 0x10
		public TransactionDescription transaction; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <OnCoinsPackClicked>b__0() { }

	}

	[CompilerGenerated]
	private struct <OnCoinsPackClickConfirmed>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterCoinsInputRules <>4__this; //Field offset: 0x28
		public TransactionDescription transaction; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x18
	private readonly CryptoCoinsPackViewDescriptions _cryptoCoinsPackViewDescriptions; //Field offset: 0x20
	private readonly BattleActions _inputActions; //Field offset: 0x28
	private bool _isInProgress; //Field offset: 0x30

	public SkinCenterCoinsInputRules(GlobalModel globalModel, GlobalLocalizationKeys localizationKeys, CryptoCoinsPackViewDescriptions cryptoCoinsPackViewDescriptions, BattleActions inputActions) { }

	[AsyncStateMachine(typeof(<OnCoinsPackClickConfirmed>d__7))]
	private void OnCoinsPackClickConfirmed(TransactionDescription transaction) { }

	public void OnCoinsPackClicked(CryptoCoinsPackDescription coinsPackToBuy) { }

}

