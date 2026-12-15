namespace Game.Battle.UiUpdater;

public class CopSalaryBattleNotificationUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly ResourceNotificationModel _resourceNotificationModel; //Field offset: 0x18
	private CoinsModel _coinsModel; //Field offset: 0x20
	private int _wasValue; //Field offset: 0x28

	public CopSalaryBattleNotificationUpdater(IBattleEntitiesModel battleEntitiesModel, ResourceNotificationModel resourceNotificationModel) { }

	public override void Update() { }

}

