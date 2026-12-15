namespace Game.Battle.UiUpdater;

public class TipFrameUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly TipPanelView _tipPanelView; //Field offset: 0x18
	private int _wantedPoints; //Field offset: 0x20
	private bool _isRobber; //Field offset: 0x24
	private bool _isBecomeRobber; //Field offset: 0x25
	private bool _isInited; //Field offset: 0x26

	public TipFrameUpdater(IBattleEntitiesModel battleEntitiesModel, TipPanelView tipPanelView) { }

	public override void Update() { }

}

