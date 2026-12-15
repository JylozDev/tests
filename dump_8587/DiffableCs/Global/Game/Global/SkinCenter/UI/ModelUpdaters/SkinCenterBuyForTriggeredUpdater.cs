namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterBuyForTriggeredUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <BuyCoins>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int needCryptoCoins; //Field offset: 0x20
		public SkinCenterBuyForTriggeredUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnBuySkinMessage>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterBuyForTriggeredUpdater <>4__this; //Field offset: 0x28
		public ITemporaryIdentified skin; //Field offset: 0x30
		public IMessage message; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40
		private object <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly ICoinsReadonlyModel _cryptoCoinsModel; //Field offset: 0x20
	private readonly ICoinsReadonlyModel _coinsModel; //Field offset: 0x28
	private readonly IRoomConnection _buySkinRoom; //Field offset: 0x30
	private readonly IRoomConnection _buyCryptoRoom; //Field offset: 0x38
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x40
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x48
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x50
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x58
	private readonly IPaymentsProcessor _paymentsProcessor; //Field offset: 0x60
	private readonly PaymentsModel _paymentsModel; //Field offset: 0x68
	private readonly CryptoCoinsPackViewDescriptions _viewDescriptions; //Field offset: 0x70
	private readonly SkinCenterShopPacksModel _shopPacksModel; //Field offset: 0x78
	private readonly INow _now; //Field offset: 0x80
	private readonly bool _isBattlePassAvailable; //Field offset: 0x88
	private readonly bool _canBuyCrypto; //Field offset: 0x89
	private readonly LocalizedString _cantBuyCryptoReason; //Field offset: 0x90
	private readonly ProcessingScreenModel _processingScreenModel; //Field offset: 0x98
	private readonly BattleActions _inputActions; //Field offset: 0xA0
	private bool _isInProgress; //Field offset: 0xA8

	public SkinCenterBuyForTriggeredUpdater(GlobalModel globalModel, IRoomConnection buySkinRoom, IRoomConnection buyCryptoRoom, GlobalScreenContent content, bool canBuyCrypto, LocalizedString cantBuyCryptoReason, ICoinsReadonlyModel cryptoCoinsModel, ICoinsReadonlyModel coinsModel, SkinCenterShopPacksModel shopPacksModel, INow now, bool isBattlePassAvailable, BattleActions inputActions) { }

	[AsyncStateMachine(typeof(<BuyCoins>d__28))]
	private Task BuyCoins(int needCryptoCoins) { }

	private void OnBuyFor() { }

	[AsyncStateMachine(typeof(<OnBuySkinMessage>d__25))]
	private void OnBuySkinMessage(ITemporaryIdentified skin, IMessage message) { }

	private void OnCharacterBuy(CharacterTabDescription characterTab, ITemporaryIdentified skin) { }

	private bool TryGoToBattlePassReward(ITemporaryIdentified skin) { }

	private bool TryGoToPack(ITemporaryIdentified skin) { }

	public override void Update() { }

}

