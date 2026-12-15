namespace Game.Battle.EntityModel.Vehicles.Stats.Views;

public class VehicleStatsDebugView : MonoBehaviour
{
	private class VehicleDataContext
	{
		public Vector3 DeadReckoningCenterOfMassWorldPosition; //Field offset: 0x10
		public Quaternion DeadReckoningCenterOfMassWorldOrientation; //Field offset: 0x1C
		public Vector3 DeadReckoningPivotWorldPosition; //Field offset: 0x2C
		public Quaternion DeadReckoningPivotWorldOrientation; //Field offset: 0x38
		public Vector3 DeadReckoningBasisX; //Field offset: 0x48
		public Vector3 DeadReckoningBasisY; //Field offset: 0x54
		public Vector3 DeadReckoningBasisZ; //Field offset: 0x60

		public VehicleDataContext() { }

	}

	[SerializeField]
	private GameObject _gameObject; //Field offset: 0x20
	private VehicleClientModel _clientModel; //Field offset: 0x28
	private VehicleModel _serverModel; //Field offset: 0x30
	private bool _isEnabled; //Field offset: 0x38
	private PhysicsSceneModel _physicsSceneModel; //Field offset: 0x40
	private VehicleStatsDebugDrawType _debugDrawType; //Field offset: 0x48
	private readonly VehicleDataContext _vehicleDataContext; //Field offset: 0x50

	public VehicleStatsDebugView() { }

	public void SetDebugDrawType(VehicleStatsDebugDrawType debugDrawType) { }

	public void SetEnabled(bool value) { }

	public void SetPhysicsSceneModel(PhysicsSceneModel physicsSceneModel) { }

	public void SetVehicle(VehicleClientModel clientModel, VehicleModel serverModel) { }

	private void Start() { }

}

