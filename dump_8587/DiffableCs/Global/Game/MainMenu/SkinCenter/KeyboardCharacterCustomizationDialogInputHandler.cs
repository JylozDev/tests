namespace Game.MainMenu.SkinCenter;

public class KeyboardCharacterCustomizationDialogInputHandler : IInputHandler
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly ValueTuple<InputMask, IUpdater>[] _handlers; //Field offset: 0x20
	private readonly ValueTuple<InputMask, IUpdater>[] _emptyHandlers; //Field offset: 0x28

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		 get { } //Length: 51
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 3
	}

	public KeyboardCharacterCustomizationDialogInputHandler(GlobalModel globalModel, Action showQuitDialog, SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, KeyboardCharacterCustomizationDialogView view, InputActions inputActions, IRoomConnection regionUserConnection, ClickableItemsModel<SkinCenterTab> clickableTabsModel, SkinCenterModel skinCenterModel) { }

	private void Confirm() { }

	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnSettingsClicked() { }

}

