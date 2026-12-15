namespace Game.Battle.ClanBattle.Conquest;

public class ClanBattleConquestObjectTargetActions
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly LocationClanBattleConquestObjectDescription _conquestObjectDescription; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TargetAction <Open>k__BackingField; //Field offset: 0x38

	public TargetAction Open
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleConquestObjectTargetActions(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, LocationClanBattleConquestObjectDescription conquestObjectDescription) { }

	[CompilerGenerated]
	private void <OpenDialog>g__ShowDialog|9_0() { }

	[CompilerGenerated]
	public TargetAction get_Open() { }

	private void OpenDialog() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

