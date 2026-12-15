namespace Game.Battle.EntityModel.Plot.Builder;

public class BuilderPanelTargetActions : IPlotInteractiveActions
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly InventoryDialogModel _dialogModel; //Field offset: 0x28
	private readonly int _plotId; //Field offset: 0x30
	private readonly CodexDescription _codex; //Field offset: 0x38
	private readonly int _planningBoardEntityId; //Field offset: 0x40
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x48
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x50
	[CompilerGenerated]
	private readonly TargetAction <EvictAction>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly TargetAction <UseAction>k__BackingField; //Field offset: 0x60

	public TargetAction EvictAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override TargetAction UseAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderPanelTargetActions(GlobalModel globalModel, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription, InventoryDialogModel dialogModel, int plotId, CodexDescription codex, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel) { }

	[CompilerGenerated]
	private void <OpenBuilder>g__OpenDialog|17_0() { }

	[CompilerGenerated]
	public TargetAction get_EvictAction() { }

	[CompilerGenerated]
	public override TargetAction get_UseAction() { }

	private void OpenBuilder() { }

	private void SendEvictAction() { }

	private bool TryGetArchitectTableEntityId(out int entityId) { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

