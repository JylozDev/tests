namespace Game.Global.Clan;

public class PostAppointmentInClanChatUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly SystemChatMessageSource _clanChat; //Field offset: 0x18
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x20
	private readonly ClanConquestObjectTypeViewDescriptions _conquestObjectsViewDescriptions; //Field offset: 0x28
	private readonly SectorsViewDescription _conquestSectorViewDescriptions; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38

	public PostAppointmentInClanChatUpdater(ClanModel clanModel, GlobalScreenContent globalScreenContent, INow now) { }

	public override void Update() { }

}

