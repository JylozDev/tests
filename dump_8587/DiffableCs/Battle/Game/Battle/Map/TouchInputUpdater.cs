namespace Game.Battle.Map;

internal class TouchInputUpdater : IInputHandler
{
	private readonly MapDialogModel _mapDialogModel; //Field offset: 0x10
	private readonly BattleUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x20
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x28
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _globalUISoundModel; //Field offset: 0x38
	private bool _isRequest; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x48

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public TouchInputUpdater(InputActions inputActions, TouchMapDialogView mapDialogView, IRoomConnection roomConnectionsBattle, PointerButtonsItemModel openTooltipButtonsModel, PointerButtonsCargoModel pointerButtonsCargoModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalModel globalModel, MapSizeModel mapSizeModel, MapModel mapModel, GeneralContextActionRules contextActionRules) { }

	private void CloseMap() { }

	private void CloseMapObjectInfoPanel() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnClickObjectivesPanelToggleVisibility() { }

	private void ReportSettlementName() { }

}

