namespace Game.Battle.ClanBattle;

public class ClanBattleChatGreetingsUpdater : IUpdater
{
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x10
	private readonly SystemChatMessageSource _rulesSource; //Field offset: 0x18
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x20
	private readonly Text<String> _greetings; //Field offset: 0x28
	private SectorDescription _sectorDescription; //Field offset: 0x30

	public ClanBattleChatGreetingsUpdater(BattleModel battleModel, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

