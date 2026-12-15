namespace Game.Battle.BattlePass;

public class BattlePassCurrencyNotificationUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly ResourceNotificationModel _resourceNotificationModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly BattlePassViewDescriptions _battlePassViewDescriptions; //Field offset: 0x28
	private bool _wasInit; //Field offset: 0x30
	private int _lastCurrency; //Field offset: 0x34
	private bool _lastOverflowToggle; //Field offset: 0x38

	public BattlePassCurrencyNotificationUpdater(IBattleEntitiesModel battleEntitiesModel, ResourceNotificationModel resourceNotificationModel, INow now, BattlePassViewDescriptions battlePassViewDescriptions) { }

	private void Enqueue(int earned) { }

	private void EnqueueMaxPoints() { }

	public override void Update() { }

}

