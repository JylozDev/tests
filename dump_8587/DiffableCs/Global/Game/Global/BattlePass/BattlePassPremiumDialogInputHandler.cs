namespace Game.Global.BattlePass;

public class BattlePassPremiumDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public BattlePassPremiumDialogView view; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <.ctor>b__0() { }

	}

	private readonly BattlePassPremiumDialogModel _dialogModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x20

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public BattlePassPremiumDialogInputHandler(BattlePassPremiumDialogModel dialogModel, PointerButtonsItemModel tooltipItems, TooltipModel tooltipModel, GlobalUISoundModel uiSoundModel, BattlePassPurchaseRules purchaseRules, TriggerMode tooltipTriggerMode, InputActions inputActions, BattlePassPremiumDialogView view) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnClose() { }

}

