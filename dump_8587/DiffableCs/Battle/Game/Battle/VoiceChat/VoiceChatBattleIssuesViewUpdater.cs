namespace Game.Battle.VoiceChat;

public class VoiceChatBattleIssuesViewUpdater : IUpdater
{
	private readonly EosGlobalModel _eosGlobalModel; //Field offset: 0x10
	private readonly GameObject _issuesView; //Field offset: 0x18
	private Nullable<Boolean> _hasIssues; //Field offset: 0x20

	public VoiceChatBattleIssuesViewUpdater(EosGlobalModel eosGlobalModel, GameObject issuesView) { }

	public override void Update() { }

}

