namespace Game.Battle;

public class DisableActionUiUpdater : IUpdater
{
	private const int ActiveGroup = 0; //Field offset: 0x0
	private const int InactiveGroup = 1; //Field offset: 0x0
	private readonly StateGroup _rechargeButtonStateGroup; //Field offset: 0x10
	private readonly StateGroup _shotButtonState; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20

	public DisableActionUiUpdater(TouchUiView touchUiView, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

