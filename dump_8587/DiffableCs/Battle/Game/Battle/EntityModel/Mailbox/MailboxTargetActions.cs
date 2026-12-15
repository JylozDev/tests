namespace Game.Battle.EntityModel.Mailbox;

public class MailboxTargetActions
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly MailDialogModel _mailDialogModel; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetAction <UseAction>k__BackingField; //Field offset: 0x30

	public TargetAction UseAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailboxTargetActions(GlobalModel globalModel, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription) { }

	[CompilerGenerated]
	public TargetAction get_UseAction() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void Use() { }

}

