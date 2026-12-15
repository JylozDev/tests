namespace Game.Battle.Entities.WindowBlinds;

public class WindowBlindsTargetActions
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly WindowBlindsEntityModel _entityModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetAction <Open>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TargetAction <Close>k__BackingField; //Field offset: 0x38

	public TargetAction Close
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction Open
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WindowBlindsTargetActions(GlobalModel globalModel, BattleModel battleModel, WindowBlindsEntityModel entityModel, BattleScreenContent battleScreenContent) { }

	private void CloseBlinds() { }

	[CompilerGenerated]
	public TargetAction get_Close() { }

	[CompilerGenerated]
	public TargetAction get_Open() { }

	private void OpenBlinds() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

