namespace Game.Battle.Entities.SafeDoor.ClosePanel;

public class SafeClosePanelTargetActions
{
	private readonly int _entityId; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TargetAction <Close>k__BackingField; //Field offset: 0x38

	public TargetAction Close
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SafeClosePanelTargetActions(int entityId, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent) { }

	private void CloseSafe() { }

	[CompilerGenerated]
	public TargetAction get_Close() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

