namespace Game.Battle.VoiceChat;

public class VoiceChatBattleDebugUpdater : IUpdater
{
	private readonly IUpdater[] _updaters; //Field offset: 0x10

	public VoiceChatBattleDebugUpdater(EosGlobalModel eosGlobalModel, BattleModel battleModel, BattleScreenView view, VoiceChatBattleDebugView voiceChatBattleDebugView, UiContainersView uiContainersView, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

