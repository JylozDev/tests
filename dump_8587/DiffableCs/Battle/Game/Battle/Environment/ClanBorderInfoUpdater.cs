namespace Game.Battle.Environment;

public class ClanBorderInfoUpdater : IUpdater
{
	private readonly List<ClanBorderInfoView> _clanBorderInfo; //Field offset: 0x10
	private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions; //Field offset: 0x18
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x20
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x28
	private bool _isInitialized; //Field offset: 0x30

	public ClanBorderInfoUpdater(List<ClanBorderInfoView> clanBorderInfo, GlobalModel globalModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions) { }

	public override void Update() { }

	private void UpdateClanBordersInfo(ClanConquestSectorModel conquestSectorModel) { }

}

