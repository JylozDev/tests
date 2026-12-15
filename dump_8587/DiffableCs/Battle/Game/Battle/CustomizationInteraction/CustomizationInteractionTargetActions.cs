namespace Game.Battle.CustomizationInteraction;

public class CustomizationInteractionTargetActions : IPlotInteractiveActions
{
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly SkinCenterDialogModel _skinCenterDialogModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly CustomizationInteractionView _view; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TargetAction <UseAction>k__BackingField; //Field offset: 0x38

	public override TargetAction UseAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CustomizationInteractionTargetActions(GlobalModel globalModel, BattleModel battleModel, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription, CustomizationInteractionView view) { }

	[CompilerGenerated]
	public override TargetAction get_UseAction() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void Use() { }

}

