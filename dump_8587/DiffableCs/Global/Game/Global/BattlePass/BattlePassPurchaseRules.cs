namespace Game.Global.BattlePass;

public class BattlePassPurchaseRules
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LocalizedString <.cctor>b__47_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x10
		public BattlePassDescription battlePass; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal void <BuyPremium>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x10
		public BattlePassDescription battlePass; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		internal void <BuyPremiumPlus>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x10
		public BattlePassDescription battlePass; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		internal bool <ConfirmCryptoCoinsPurchase>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x10
		public BattlePassDescription battlePass; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal void <OnBuyPremiumPlusConfirmed>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x10
		public Action onAccepted; //Field offset: 0x18

		public <>c__DisplayClass44_0() { }

		internal void <ShowRewardsReceived>g__Accept|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		public BattlePassPremiumRewardDescription reward; //Field offset: 0x10
		public CharacterSexDescription sex; //Field offset: 0x18
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x20

		public <>c__DisplayClass45_0() { }

		internal Sprite <CreateItem>b__0() { }

	}

	[CompilerGenerated]
	private struct <BuyCryptoCoins>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x28
		public int needCryptoCoins; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnBuyPremiumConfirmed>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x28
		public BattlePassDescription battlePass; //Field offset: 0x30
		private List<BattlePassPremiumRewardDescription> <rewards>5__2; //Field offset: 0x38
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnBuyPremiumPlusConfirmed>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x28
		public BattlePassDescription battlePass; //Field offset: 0x30
		private <>c__DisplayClass27_0 <>8__1; //Field offset: 0x38
		private List<BattlePassPremiumRewardDescription> <rewards>5__2; //Field offset: 0x40
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendCryptoCoinsPurchase>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x20
		public Message message; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendItemRewardPurchase>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x28
		public Message message; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendPremiumRewardPurchase>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BattlePassPurchaseRules <>4__this; //Field offset: 0x28
		public Message message; //Field offset: 0x30
		public BattlePassPremiumRewardDescription reward; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static readonly Func<LocalizedString> NoShopActionsRestriction; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattlePassModel _battlePassModel; //Field offset: 0x18
	private readonly BattlePassAwardsModel _battlePassAwards; //Field offset: 0x20
	private readonly Func<Int32> _getPoints; //Field offset: 0x28
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x30
	private readonly ICoinsReadonlyModel _cryptoCoinsModel; //Field offset: 0x38
	private readonly ICoinsReadonlyModel _coinsModel; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private readonly IRoomConnection _roomConnection; //Field offset: 0x50
	private readonly IRoomConnection _buyCryptoRoomConnection; //Field offset: 0x58
	private readonly Func<Boolean> _canBuyItemRewards; //Field offset: 0x60
	private readonly Func<LocalizedString> _getShopActionsRestriction; //Field offset: 0x68
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x70
	private readonly BattlePassViewDescriptions _viewDescriptions; //Field offset: 0x78
	private readonly BattleActions _inputActions; //Field offset: 0x80
	private readonly Text<Money> _buyButtonText; //Field offset: 0x88
	private bool _isInProgress; //Field offset: 0x90

	private static BattlePassPurchaseRules() { }

	public BattlePassPurchaseRules(GlobalModel globalModel, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, Func<Int32> getPoints, SkinCenterModel skinCenterModel, ICoinsReadonlyModel cryptoCoinsModel, ICoinsReadonlyModel coinsModel, INow now, IRoomConnection roomConnection, IRoomConnection buyCryptoRoomConnection, Func<Boolean> canBuyItemRewards, Func<LocalizedString> getShopActionsRestriction, GlobalScreenContent globalScreenContent, BattleActions inputActions) { }

	private void AddNotClaimedStartingRewards(BattlePassDescription battlePass, List<BattlePassPremiumRewardDescription> rewards) { }

	[AsyncStateMachine(typeof(<BuyCryptoCoins>d__25))]
	private void BuyCryptoCoins(int needCryptoCoins) { }

	private void BuyFreeReward(BattlePassDescription battlePass, int index) { }

	public void BuyPremium() { }

	public void BuyPremiumPlus() { }

	private void BuyPremiumReward(BattlePassDescription battlePass, int index) { }

	private void BuyRepeatableReward(BattlePassDescription battlePass) { }

	public void BuyReward(BattlePassRewardId reward) { }

	private void ClaimMainReward(BattlePassDescription battlePass) { }

	private void ConfirmCryptoCoinsPurchase(BattlePassDescription battlePass, int price, Text title, Text description, Action onConfirmed) { }

	private ModalLayoutItemModel CreateItem(BattlePassPremiumRewardDescription reward) { }

	private CellDescription GetModalCell(BattlePassPremiumRewardDescription reward, CharacterSexDescription sex) { }

	private Text GetNotification(BattlePassRewardRestriction restriction) { }

	private bool IsActiveBattlePass(BattlePassDescription battlePass) { }

	public bool IsSeasonActive() { }

	[AsyncStateMachine(typeof(<OnBuyPremiumConfirmed>d__26))]
	private void OnBuyPremiumConfirmed(BattlePassDescription battlePass) { }

	[AsyncStateMachine(typeof(<OnBuyPremiumPlusConfirmed>d__27))]
	private void OnBuyPremiumPlusConfirmed(BattlePassDescription battlePass) { }

	[AsyncStateMachine(typeof(<SendCryptoCoinsPurchase>d__29))]
	private Task<Boolean> SendCryptoCoinsPurchase(Message message) { }

	[AsyncStateMachine(typeof(<SendItemRewardPurchase>d__36))]
	private void SendItemRewardPurchase(Message message) { }

	[AsyncStateMachine(typeof(<SendPremiumRewardPurchase>d__37))]
	private void SendPremiumRewardPurchase(Message message, BattlePassPremiumRewardDescription reward) { }

	private void ShowError(IValue error) { }

	private void ShowError(string notification) { }

	private void ShowMainRewardSkin(BattlePassDescription battlePass) { }

	private void ShowPremiumRewardsReceived(List<BattlePassPremiumRewardDescription> rewards, Action onAccepted) { }

	public void ShowRewardSkin(BattlePassRewardId reward) { }

	private void ShowRewardsReceived(List<ModalLayoutItemModel> items, Action onAccepted) { }

	private void ShowSkin(BattlePassPremiumRewardDescription reward) { }

	private bool TryShowShopActionsRestriction() { }

}

