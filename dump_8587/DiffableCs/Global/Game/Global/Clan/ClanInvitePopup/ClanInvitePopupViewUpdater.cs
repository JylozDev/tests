namespace Game.Global.Clan.ClanInvitePopup;

public class ClanInvitePopupViewUpdater : IUpdater
{
	private readonly ClanInvitePopupView _popupView; //Field offset: 0x10
	private readonly ClanInvitePopupModel _popupModel; //Field offset: 0x18
	private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions; //Field offset: 0x20
	private readonly ISetNow _now; //Field offset: 0x28
	private ClanEmblemDescription _emblem; //Field offset: 0x30

	public ClanInvitePopupViewUpdater(ClanInvitePopupView popupView, ClanInvitePopupModel popupModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions, ISetNow now) { }

	public override void Update() { }

}

