namespace Game.Battle.SettlementBuilder.Slot;

public class CargoExchangeWorkbenchUpgradeSpeedupVfxUpdater : IUpdater
{
	private readonly CargoExchangeWorkbenchModel _model; //Field offset: 0x10
	private readonly IDisposableContent<ParticleSystem> _vfx; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private bool _exchanging; //Field offset: 0x28

	public CargoExchangeWorkbenchUpgradeSpeedupVfxUpdater(CargoExchangeWorkbenchModel model, IComponentInstantiateContent<ParticleSystem> particleTemplate, Transform parent, INow now, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	public override void Update() { }

}

