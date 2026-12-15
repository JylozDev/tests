namespace Game.Battle.UiUpdater;

public class ArrestedPanelViewUpdater : IUpdater
{
	private readonly GlobalInputHoldModel _holdModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly ForceLeavePanelView _view; //Field offset: 0x28
	private bool _isArrestingActive; //Field offset: 0x30

	public ArrestedPanelViewUpdater(GlobalInputHoldModel holdModel, IBattleEntitiesModel battleEntitiesModel, INow now, ForceLeavePanelView view) { }

	public override void Update() { }

}

