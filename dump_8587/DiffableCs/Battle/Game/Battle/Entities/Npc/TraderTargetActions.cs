namespace Game.Battle.Entities.Npc;

public class TraderTargetActions
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly BattleNpcModel _npcModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly NpcView _npcView; //Field offset: 0x30
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x38
	private readonly TalkViewDescriptions _talkViewDescriptions; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <TradeAction>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetAction <TalkAction>k__BackingField; //Field offset: 0x50

	public TargetAction TalkAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction TradeAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TraderTargetActions(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, BattleNpcModel npcModel, NpcView npcView) { }

	[CompilerGenerated]
	private void <Trade>g__ShowDialog|14_0() { }

	[CompilerGenerated]
	public TargetAction get_TalkAction() { }

	[CompilerGenerated]
	public TargetAction get_TradeAction() { }

	private void Talk() { }

	private void Trade() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

