namespace Models.Models.PlotVehicleSlotCollidersModel;

public interface IPlotVehicleSlotCollidersModel
{

	public HashSet<PhysicsBodyId> Bodies
	{
		 get { } //Length: 0
	}

	public void Destroy(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	public HashSet<PhysicsBodyId> get_Bodies() { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

