namespace Game.Battle.EntityModel.Container;

public class ContainerDeferredOpenUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly DeferredOpenModel _model; //Field offset: 0x18
	private readonly ObserverRequestModel _observerRequestModel; //Field offset: 0x20
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x28

	public ContainerDeferredOpenUpdater(BattleModel battleModel) { }

	private void OpenByEntityId(int inventoryEntityId) { }

	public override void Update() { }

}

