namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench;

public class CargoProductionWorkbenchTargetActions
{
	private readonly CargoProductionWorkbenchModel _model; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _notificationModel; //Field offset: 0x20
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x28
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x30
	private readonly CargoProductionWorkbenchViewDescriptions _viewDescriptions; //Field offset: 0x38
	private readonly BattleActions _inputActions; //Field offset: 0x40
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x48
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x50
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x58
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x60
	private readonly INow _now; //Field offset: 0x68
	private readonly UpdaterPool _updaterPool; //Field offset: 0x70
	[CompilerGenerated]
	private readonly TargetAction <PutCargoAction>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TargetAction <StopProcessAction>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly TargetAction <DrainReagentsAction>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly TargetAction <OpenBuilderAction>k__BackingField; //Field offset: 0x90

	public TargetAction DrainReagentsAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction OpenBuilderAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TargetAction PutCargoAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction StopProcessAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoProductionWorkbenchTargetActions(CargoProductionWorkbenchModel model, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool) { }

	[CompilerGenerated]
	public TargetAction get_DrainReagentsAction() { }

	[CompilerGenerated]
	public TargetAction get_OpenBuilderAction() { }

	[CompilerGenerated]
	public TargetAction get_PutCargoAction() { }

	[CompilerGenerated]
	public TargetAction get_StopProcessAction() { }

	private void OpenBuilder() { }

	private void StartProcess() { }

	private void StopProcess() { }

	private void StopProcessInternal() { }

	private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id) { }

}

