namespace Game.Battle.Map;

public class MapBuildingTitlePanelInfoViewUpdater : IUpdater
{
	private readonly MapTitlePanelView _view; //Field offset: 0x10
	private readonly LocalizedString _title; //Field offset: 0x18
	private readonly string _suffix; //Field offset: 0x20
	private readonly GlobalModel _globalModel; //Field offset: 0x28
	private readonly SettlementModel _settlementModel; //Field offset: 0x30
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x38
	private readonly RealmBattleStateModel _realmBattleStateModel; //Field offset: 0x40
	private readonly string _settlementName; //Field offset: 0x48
	private readonly string _unknownOwner; //Field offset: 0x50
	private readonly RealmVersion _realmVersion; //Field offset: 0x58
	private string _ownerName; //Field offset: 0x60
	private string _ownerTag; //Field offset: 0x68

	public MapBuildingTitlePanelInfoViewUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, MapTitlePanelView view, LocalizedString title, string suffix) { }

	public override void Update() { }

}

