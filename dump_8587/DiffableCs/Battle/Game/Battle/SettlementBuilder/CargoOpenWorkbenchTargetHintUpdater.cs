namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchTargetHintUpdater : IUpdater
{
	private readonly Dictionary<Int32, CargoOpenWorkbenchSlotModel> _slots; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly ITargetObject _targetObject; //Field offset: 0x20
	private readonly TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x28
	private bool _isVisible; //Field offset: 0x30

	public CargoOpenWorkbenchTargetHintUpdater(TargetHintObjectsModel targetHintObjectsModel, ITargetObject targetObject, IBattleEntitiesModel battleEntitiesModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	private bool HasEmptySlot() { }

	public override void Update() { }

}

