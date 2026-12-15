namespace Models.Systems;

public class PhysicsDebugClientNotPredictedVehiclesSpringStateSystem : IUpdateSystem
{
	private readonly List<CarModel> _notPredictedCars; //Field offset: 0x10
	private readonly List<HelicopterModel> _notPredictedHelicopters; //Field offset: 0x18
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x20
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x28

	public PhysicsDebugClientNotPredictedVehiclesSpringStateSystem(List<CarModel> notPredictedCars, List<HelicopterModel> notPredictedHelicopters, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	public override void Update(ITick tick) { }

}

