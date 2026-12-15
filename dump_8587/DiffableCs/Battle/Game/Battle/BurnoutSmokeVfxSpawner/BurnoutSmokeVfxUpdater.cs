namespace Game.Battle.BurnoutSmokeVfxSpawner;

public class BurnoutSmokeVfxUpdater : IUpdater
{
	private readonly BurnoutSmokeVfxModel _burnoutSmokeVfxModel; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"carWheelClientData", "vfx"})]
	private readonly HashSet<ValueTuple`2<CarWheelClientData, BurnoutSmokeVfx>> _currentVfxes; //Field offset: 0x18

	public BurnoutSmokeVfxUpdater(BurnoutSmokeVfxModel burnoutSmokeVfxModel, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

