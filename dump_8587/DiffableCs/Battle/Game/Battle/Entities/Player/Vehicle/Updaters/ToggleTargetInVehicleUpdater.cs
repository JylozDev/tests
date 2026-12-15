namespace Game.Battle.Entities.Player.Vehicle.Updaters;

public class ToggleTargetInVehicleUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public ToggleTargetInVehicleUpdater <>4__this; //Field offset: 0x10
		public TargetModel targetModel; //Field offset: 0x18
		public TargetModel inVehicleTargetModel; //Field offset: 0x20

		public <>c__DisplayClass4_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x10
	private readonly TargetModel _targetModel; //Field offset: 0x18
	private readonly TargetModel _inVehicleTargetModel; //Field offset: 0x20
	private bool _isInVehicle; //Field offset: 0x28

	public ToggleTargetInVehicleUpdater(InVehicleModel inVehicleModel, TargetModel targetModel, TargetModel inVehicleTargetModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

