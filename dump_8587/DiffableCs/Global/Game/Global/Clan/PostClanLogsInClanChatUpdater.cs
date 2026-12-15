namespace Game.Global.Clan;

public class PostClanLogsInClanChatUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly SystemChatMessageSource _chat; //Field offset: 0x18
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x20
	private readonly ClanRankViewDescriptions _clanRankViewDescriptions; //Field offset: 0x28
	private readonly ClanConquestObjectTypeViewDescriptions _conquestObjectsViewDescriptions; //Field offset: 0x30
	private readonly SectorsViewDescription _conquestSectorViewDescriptions; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private ClanLogSlotDescription _lastLogSlot; //Field offset: 0x48

	public PostClanLogsInClanChatUpdater(ClanModel clanModel, GlobalScreenContent globalScreenContent, INow now) { }

	private ClanLogSlotDescription FromIndex(int index) { }

	private void IncIndex(ref int index) { }

	private int IndexOf(ClanLogSlotDescription slot) { }

	private void PrintLog(int index) { }

	private bool TryLogToMessage(ClanLogValue value, out ValueTuple<Int64, String, String>& result) { }

	public override void Update() { }

}

