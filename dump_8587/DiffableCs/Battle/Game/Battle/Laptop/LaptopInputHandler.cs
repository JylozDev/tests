namespace Game.Battle.Laptop;

public class LaptopInputHandler : IInputHandler
{
	private readonly LaptopDialogModel _dialogModel; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x18

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 3
	}

	public LaptopInputHandler(GlobalModel globalModel, BattleModel battleModel, BattleModeDescription battleMode, Trader currentInventoryModel, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InputActions inputActions, LaptopDialogView view, ClickButtonView closeButton, LaptopDialogModel dialogModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, ItemTooltipView tooltipView, Camera uiCamera, IRoomConnection roomConnection, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private void CloseDialog() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

}

