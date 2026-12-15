namespace Game.Battle.Entities.Plot.Builder;

public class PlotVehicleCollidersUpdater : IClientUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public PlotVehicleCollidersUpdater<TPlotVehicleSlotDescription, TVehicleDescription> <>4__this; //Field offset: 0x0
		public PhysicsSceneModel physicsSceneModel; //Field offset: 0x0
		public PhysicsBodiesModel physicsBodiesModel; //Field offset: 0x0

		public <>c__DisplayClass5_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> _plotVehicleModel; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x0
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x0
	private TVehicleDescription _description; //Field offset: 0x0
	private bool _hasColliders; //Field offset: 0x0

	public PlotVehicleCollidersUpdater`2(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

