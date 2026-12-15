namespace Game.Battle.EntityModel.Plot.PlanningBoard;

public class PlanningBoardTargetActions : IPlotInteractiveActions
{
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly AchievementsDialogModel _dialogModel; //Field offset: 0x20
	private readonly LocationPlanningBoardView _locationPlanningBoardView; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetAction <UseAction>k__BackingField; //Field offset: 0x30

	public override TargetAction UseAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlanningBoardTargetActions(PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription, AchievementsDialogModel dialogModel, LocationPlanningBoardView locationPlanningBoardView) { }

	[CompilerGenerated]
	public override TargetAction get_UseAction() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void Use() { }

}

