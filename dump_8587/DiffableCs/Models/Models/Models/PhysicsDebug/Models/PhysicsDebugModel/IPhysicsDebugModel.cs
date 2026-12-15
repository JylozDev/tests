namespace Models.Models.PhysicsDebug.Models.PhysicsDebugModel;

public interface IPhysicsDebugModel
{

	public void AddBattleCharacter(int entityId, BattleCharacterConfig config) { }

	public void AddCar(int entityId, CarDescription description) { }

	public void AddHelicopter(int entityId, HelicopterDescription description) { }

	public void AddKinematicObjectsController(int entityId) { }

	public void Clear() { }

	public PhysicsDebugBattleCharacterSubTickData GetBattleCharacterSubTickData(int entityId) { }

	public PhysicsDebugBattleCharacterTickData GetBattleCharacterTickData(int entityId) { }

	public PhysicsDebugCarSubTickData GetCarSubTickData(int entityId) { }

	public PhysicsDebugCarTickData GetCarTickData(int entityId) { }

	public PhysicsDebugHelicopterSubTickData GetHelicopterSubTickData(int entityId) { }

	public PhysicsDebugHelicopterTickData GetHelicopterTickData(int entityId) { }

	public PhysicsDebugKinematicObjectsControllerSubTickData GetKinematicObjectsControllerSubTickData(int entityId) { }

	public PhysicsDebugKinematicObjectsControllerTickData GetKinematicObjectsControllerTickData(int entityId) { }

	public PhysicsDebugTickData GetTickData() { }

	public void StartNewSubTick() { }

	public void StartNewTick(long tickIndex) { }

}

