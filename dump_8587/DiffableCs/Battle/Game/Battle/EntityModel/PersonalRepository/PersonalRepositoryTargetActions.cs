namespace Game.Battle.EntityModel.PersonalRepository;

public class PersonalRepositoryTargetActions
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TargetAction <OpenAction>k__BackingField; //Field offset: 0x20

	public TargetAction OpenAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PersonalRepositoryTargetActions(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent) { }

	[CompilerGenerated]
	public TargetAction get_OpenAction() { }

	private void Open() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

