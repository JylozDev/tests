namespace Game.Battle.Map;

internal class KeyboardInputUpdater : IInputHandler
{
	private readonly MapDialogModel _mapDialogModel; //Field offset: 0x10
	private readonly BattleUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly Vector2 _centerOffset; //Field offset: 0x20
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x28
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x30
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x38
	private readonly GlobalUISoundModel _globalUISoundModel; //Field offset: 0x40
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

	public KeyboardInputUpdater(GlobalModel globalModel, BattleModel battleModel, InputActions inputActions, MapDialogView mapDialogView, IRoomConnection roomConnectionsBattle, PointerButtonsItemModel openTooltipButtonsModel, PointerButtonsCargoModel pointerButtonsCargoModel, BattleScreenContent battleScreenContent, MapModel mapModel, MapSizeModel mapSizeModel, GeneralContextActionRules contextActionRules) { }

	private void BackMap() { }

	private void CloseMap() { }

	private void CloseMapObjectInfoPanel() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnClickObjectivesPanelToggleVisibility() { }

	private void ReportSettlementName() { }

}

