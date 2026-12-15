namespace Game.MainMenu.SkinCenter;

public class KeyboardMainMenuSkinCenterDialogInputHandler : IInputHandler
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly ValueTuple<InputMask, IUpdater>[] _handlers; //Field offset: 0x18
	private readonly ValueTuple<InputMask, IUpdater>[] _emptyHandlers; //Field offset: 0x20

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		 get { } //Length: 51
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 3
	}

	public KeyboardMainMenuSkinCenterDialogInputHandler(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, ClickableItemsModel<SkinCenterTab> clickableTabsModel, KeyboardSkinCenterDialogView view, InputActions inputActions, GlobalScreenContent content, IRoomConnections roomConnections, ClickableItemsModel<CryptoCoinsPackDescription> clickableCoinsPacksModel, SkinCenterModel skinCenterModel, SkinCenterShopPacksModel shopPacksModel, SkinCenterBattlePassModel skinCenterBattlePassModel, SkinCenterBattlePassViewModel skinCenterBattlePassViewModel, BattlePassPurchaseRules battlePassPurchaseRules, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

}

