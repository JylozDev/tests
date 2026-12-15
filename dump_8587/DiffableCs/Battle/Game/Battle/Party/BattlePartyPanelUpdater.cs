namespace Game.Battle.Party;

public class BattlePartyPanelUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly PartyMemberPanelsView _view; //Field offset: 0x20
	private readonly GlobalModel _globalModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly PopUpPresentationDialogModel _presentationDialogModel; //Field offset: 0x38
	private bool _isVisible; //Field offset: 0x40

	public BattlePartyPanelUpdater(GlobalModel globalModel, BattleModel battleModel, PartyMemberPanelsView panelsView, INow now, GlobalScreenContent globalScreenContent, IBattleEntitiesModel battleEntitiesModel, PopUpPresentationDialogModel presentationDialogModel) { }

	private bool IsVisible(BattleCharacterState state) { }

	public override void Update() { }

}

