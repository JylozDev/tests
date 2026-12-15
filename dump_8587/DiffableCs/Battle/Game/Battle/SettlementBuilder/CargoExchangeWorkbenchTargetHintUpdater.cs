namespace Game.Battle.SettlementBuilder;

public class CargoExchangeWorkbenchTargetHintUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly ITargetObject _targetObject; //Field offset: 0x18
	private readonly TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x20
	private readonly CargoExchangeWorkbenchModel _cargoExchangeWorkbenchModel; //Field offset: 0x28
	private bool _isVisible; //Field offset: 0x30

	public CargoExchangeWorkbenchTargetHintUpdater(TargetHintObjectsModel targetHintObjectsModel, CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel, ITargetObject targetObject, IBattleEntitiesModel battleEntitiesModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	public override void Update() { }

}

