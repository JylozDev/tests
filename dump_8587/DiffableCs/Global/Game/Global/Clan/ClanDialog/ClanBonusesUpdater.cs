namespace Game.Global.Clan.ClanDialog;

public class ClanBonusesUpdater : IUpdater
{
	private readonly ClanInfoContainerView _view; //Field offset: 0x10
	private readonly IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> _conquestObjects; //Field offset: 0x18
	private readonly IOwnedClanConquestItemsModel<SectorDescription> _conquestSectors; //Field offset: 0x20
	private readonly RealmVersion _realmVersion; //Field offset: 0x28

	public ClanBonusesUpdater(ClanInfoContainerView view, IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> conquestObjects, IOwnedClanConquestItemsModel<SectorDescription> conquestSectors, RealmVersion realmVersion) { }

	public override void Update() { }

}

