namespace Game.Global.SkinCenter.UI.Inputs;

public class SkinCenterShopPacksInputRules
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public SkinCenterShopPacksInputRules <>4__this; //Field offset: 0x10
		public ShopPackDescription pack; //Field offset: 0x18
		public bool isFeatured; //Field offset: 0x20

		public <>c__DisplayClass23_0() { }

		internal void <OnBuyPack>b__0() { }

		internal bool <OnBuyPack>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public SkinCenterShopPackPreviewModel previewModel; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_1
	{
		public ISkinCenterItemContext context; //Field offset: 0x10
		public <>c__DisplayClass31_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass31_1() { }

		internal Sprite <CreatePackPurchasedItems>b__0() { }

	}

	[CompilerGenerated]
	private struct <BuyCryptoCoins>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterShopPacksInputRules <>4__this; //Field offset: 0x28
		public int needCryptoCoins; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnBuyPackConfirmed>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterShopPacksInputRules <>4__this; //Field offset: 0x28
		public ShopPackDescription pack; //Field offset: 0x30
		public bool isFeatured; //Field offset: 0x38
		private HashSet<ShopPackItemDescription> <toUnlock>5__2; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterShopPacksModel _shopPacksModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly ShopPackOwnershipModel _shopPackOwnership; //Field offset: 0x28
	private readonly ICoinsReadonlyModel _cryptoCoinsModel; //Field offset: 0x30
	private readonly ICoinsReadonlyModel _coinsModel; //Field offset: 0x38
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x40
	private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions; //Field offset: 0x48
	private readonly CryptoCoinsPackViewDescriptions _cryptoCoinsPackViewDescriptions; //Field offset: 0x50
	private readonly IRoomConnection _roomConnection; //Field offset: 0x58
	private readonly IRoomConnection _buyCryptoRoomConnection; //Field offset: 0x60
	private readonly Text<String> _buyPackDescription; //Field offset: 0x68
	private readonly Text<String, Money> _buyPackPartsDescription; //Field offset: 0x70
	private readonly Text<Money> _buyPackButtonText; //Field offset: 0x78
	private readonly Text<String> _packPurchasedDescription; //Field offset: 0x80
	private readonly BattleActions _inputActions; //Field offset: 0x88
	private bool _isInProgress; //Field offset: 0x90

	public SkinCenterShopPacksInputRules(SkinCenterDialogModel dialogModel, SkinCenterShopPacksModel shopPacksModel, GlobalModel globalModel, ShopPackOwnershipModel shopPackOwnership, ICoinsReadonlyModel cryptoCoinsModel, ICoinsReadonlyModel coinsModel, GlobalLocalizationKeys localizationKeys, SkinCenterShopPacksViewDescriptions viewDescriptions, CryptoCoinsPackViewDescriptions cryptoCoinsPackViewDescriptions, IRoomConnection roomConnection, IRoomConnection buyCryptoRoomConnection, BattleActions inputActions) { }

	[AsyncStateMachine(typeof(<BuyCryptoCoins>d__24))]
	private void BuyCryptoCoins(int needCryptoCoins) { }

	private static IMessage CreateBuyMessage(ShopPackDescription pack, bool isFeatured) { }

	private List<ModalLayoutItemModel> CreatePackPurchasedItems() { }

	private HashSet<ShopPackItemDescription> GatherNewContentDeliveredByPack(ShopPackDescription pack, ShopPackOwnershipModel ownership) { }

	private IText GetBuyPackDescription(ShopPackDescription pack) { }

	private bool HasOwnedItems(ShopPackDescription pack) { }

	private void MarkPackContentsUnlocked(UnlockedSkinsPrefsModel unlockedSkinsPrefsModel, HashSet<ShopPackItemDescription> pack) { }

	public void OnArrowLeft() { }

	public void OnArrowRight() { }

	public void OnBuyPack() { }

	[AsyncStateMachine(typeof(<OnBuyPackConfirmed>d__27))]
	private void OnBuyPackConfirmed(ShopPackDescription pack, bool isFeatured) { }

	public void OnPackPreview() { }

	private void OnPackPurchasedDialogClosed() { }

	public void OnSexSwitch() { }

	private void ReloadPacksIfPriceOutDated(IValue error) { }

	private void ShowPackPurchasedDialog(ShopPackDescription pack) { }

	private void SwitchWeapon(int offset) { }

}

