namespace Game.Global.UI.SkinCenter;

public class KeyboardSkinCenterDialogInputHandler : IInputHandler
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly ValueTuple<InputMask, IUpdater>[] _handler; //Field offset: 0x18
	private readonly ValueTuple<InputMask, IUpdater>[] _emptyHandler; //Field offset: 0x20

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		 get { } //Length: 51
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public KeyboardSkinCenterDialogInputHandler(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, ICoinsReadonlyModel coinsModel, ICoinsReadonlyModel cryptoCoinsModel, IRoomConnection connectionInputRules, IRoomConnection connectionCoinsInputRules, IRoomConnection connectionShopPacksInputRules, ClickableItemsModel<SkinCenterTab> clickableTabsModel, ClickableItemsModel<CryptoCoinsPackDescription> clickableCoinsPacksModel, KeyboardSkinCenterDialogView view, InputActions inputActions, GlobalLocalizationKeys localizationKeys, SkinCenterModel skinCenterModel, SkinCenterShopPacksModel shopPacksModel, ShopPackOwnershipModel shopPackOwnership, SkinCenterShopPacksViewDescriptions shopPacksViewDescriptions, CryptoCoinsPackViewDescriptions cryptoCoinsPackViewDescriptions, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassPurchaseRules battlePassPurchaseRules, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

}

