namespace Game.Battle.EntityModel.PointOfInterest;

public class PointOfInterestTargetActions
{
	private readonly int _entityId; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetAction <UsePointOfInterest>k__BackingField; //Field offset: 0x30

	public TargetAction UsePointOfInterest
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PointOfInterestTargetActions(int entityId, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, LocalizedString defaultUseText, LocalizedString uniqueUseText, TargetPriorityViewDescription priority) { }

	[CompilerGenerated]
	public TargetAction get_UsePointOfInterest() { }

	private void StartUse() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

