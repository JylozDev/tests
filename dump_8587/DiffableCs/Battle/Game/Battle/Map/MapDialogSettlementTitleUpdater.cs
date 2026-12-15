namespace Game.Battle.Map;

public class MapDialogSettlementTitleUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x20
	private readonly MapDialogView _dialogView; //Field offset: 0x28
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x30
	private readonly LocalizedString _title; //Field offset: 0x38
	private readonly string _suffix; //Field offset: 0x40
	private readonly List<IUpdater> _updaters; //Field offset: 0x48
	private bool _shouldHideInfo; //Field offset: 0x50

	public MapDialogSettlementTitleUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, MapDialogView dialogView, GeneralContextActionRules contextActionRules, LocalizedString title, string suffix) { }

	public override void Update() { }

	private void UpdateStreamerSensitiveInfo() { }

	private void UpdateTitle() { }

}

