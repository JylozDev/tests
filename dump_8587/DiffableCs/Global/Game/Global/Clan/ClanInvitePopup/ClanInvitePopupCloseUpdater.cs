namespace Game.Global.Clan.ClanInvitePopup;

public class ClanInvitePopupCloseUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly ClanInvitePopupModel _popupModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public ClanInvitePopupCloseUpdater(ClanModel clanModel, ClanInvitePopupModel popupModel, INow now) { }

	public override void Update() { }

}

