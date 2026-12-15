namespace Game.Battle.Ui;

public class BollardViewUpdater : IUpdater
{
	private readonly CopsRoleData _copsRoleData; //Field offset: 0x10
	private readonly BollardButtonView _bollardView; //Field offset: 0x18
	private readonly BollardActiveModel _bollardActiveModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly InputAction _activeBollardAction; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38

	public BollardViewUpdater(BollardButtonView bollardView, BollardActiveModel bollardActiveModel, INow now, InputAction activeBollardAction) { }

	public override void Update() { }

}

