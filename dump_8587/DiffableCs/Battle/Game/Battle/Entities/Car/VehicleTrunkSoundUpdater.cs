namespace Game.Battle.Entities.Car;

public class VehicleTrunkSoundUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public VehicleTrunkSoundUpdater <>4__this; //Field offset: 0x10
		public GameObject viewSoundEmitter; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly GameObject _viewSoundEmitter; //Field offset: 0x10
	private readonly Event _carTrunk; //Field offset: 0x18
	private readonly Switch _trunkOpenedSwitch; //Field offset: 0x20
	private readonly Switch _trunkClosedSwitch; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly int _vehicleId; //Field offset: 0x38
	private bool _isOpen; //Field offset: 0x3C

	public VehicleTrunkSoundUpdater(GameObject viewSoundEmitter, Event carTrunk, Switch trunkOpenedSwitch, Switch trunkClosedSwitch, IBattleEntitiesModel battleEntitiesModel, int vehicleId, IRegisterDisposable registerDisposable) { }

	private bool IsOpened() { }

	public override void Update() { }

}

