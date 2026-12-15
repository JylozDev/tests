namespace Game.Battle.Entities.TaxPoint;

public class TaxCashPileTargetObjectHintUpdater : IUpdater
{
	private readonly TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x10
	private readonly ITargetObject _targetObject; //Field offset: 0x18
	private readonly SettlementCashModel _settlementCashModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private bool _isVisible; //Field offset: 0x30

	public TaxCashPileTargetObjectHintUpdater(TargetHintObjectsModel targetHintObjectsModel, ITargetObject targetObject, SettlementCashModel settlementCashModel, INow now, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	public override void Update() { }

}

