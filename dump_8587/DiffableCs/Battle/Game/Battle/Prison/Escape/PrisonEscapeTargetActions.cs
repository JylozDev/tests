namespace Game.Battle.Prison.Escape;

public class PrisonEscapeTargetActions
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TargetAction <Open>k__BackingField; //Field offset: 0x20

	public TargetAction Open
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PrisonEscapeTargetActions(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent) { }

	[CompilerGenerated]
	public TargetAction get_Open() { }

	private void OpenDialogAction() { }

	private void OpenRealmsList() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id) { }

}

