//Type is in global namespace

public class ForceKnockoutEndPanelViewUpdater : IUpdater
{
	private readonly GlobalInputHoldModel _holdModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly ForceLeavePanelView _view; //Field offset: 0x28
	private readonly INow _serverNow; //Field offset: 0x30
	private bool _isKnockedOut; //Field offset: 0x38

	public ForceKnockoutEndPanelViewUpdater(GlobalInputHoldModel holdModel, IBattleEntitiesModel battleEntitiesModel, INow now, ForceLeavePanelView view, INow serverNow) { }

	public override void Update() { }

}

