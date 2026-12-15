namespace Game.Battle.CopSalary;

public class CopSalaryOpenRewardWindowUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly ObserverRequestModel _observerRequestModel; //Field offset: 0x18
	private bool _hasCopSalary; //Field offset: 0x20

	public CopSalaryOpenRewardWindowUpdater(BattleModel battleModel) { }

	public override void Update() { }

}

