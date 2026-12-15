namespace Game.Battle.DialogInteraction;

public class DialogInteractionTargetActions
{
	private readonly DialogInteractionView _view; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly DialogInteractionSoundModel _soundModel; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetAction <InteractAction>k__BackingField; //Field offset: 0x30

	public TargetAction InteractAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DialogInteractionTargetActions(PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent, DialogInteractionView view, DialogInteractionSoundModel soundModel) { }

	[CompilerGenerated]
	public TargetAction get_InteractAction() { }

	private void OnShowDescription() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

