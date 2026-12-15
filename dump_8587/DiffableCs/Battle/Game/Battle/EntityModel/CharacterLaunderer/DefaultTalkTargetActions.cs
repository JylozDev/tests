namespace Game.Battle.EntityModel.CharacterLaunderer;

public class DefaultTalkTargetActions
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly LocalizedString _targetName; //Field offset: 0x20
	private readonly int _entityId; //Field offset: 0x28
	private readonly TalkViewDescriptions _talkViewDescriptions; //Field offset: 0x30
	private readonly TalkDescription _talk; //Field offset: 0x38
	private readonly TalkDialogSceneView _talkDialogSceneView; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <TalkAction>k__BackingField; //Field offset: 0x48

	public TargetAction TalkAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefaultTalkTargetActions(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, int entityId, LocalizedString targetName, TalkDescription talkDescription, TalkDialogSceneView talkDialogSceneView) { }

	[CompilerGenerated]
	public TargetAction get_TalkAction() { }

	private void Talk() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

