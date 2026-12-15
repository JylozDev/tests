namespace Models.Models.PhysicsDebug.Models.PhysicsDebugModel;

public class PhysicsDebugModel : IPhysicsDebugModel
{
	private readonly PhysicsDebugTickData _data; //Field offset: 0x10
	private int _subTickIndex; //Field offset: 0x18

	public PhysicsDebugModel() { }

	public override void AddBattleCharacter(int entityId, BattleCharacterConfig config) { }

	public override void AddCar(int entityId, CarDescription description) { }

	public override void AddHelicopter(int entityId, HelicopterDescription description) { }

	public override void AddKinematicObjectsController(int entityId) { }

	public override void Clear() { }

	public override PhysicsDebugBattleCharacterSubTickData GetBattleCharacterSubTickData(int entityId) { }

	public override PhysicsDebugBattleCharacterTickData GetBattleCharacterTickData(int entityId) { }

	public override PhysicsDebugCarSubTickData GetCarSubTickData(int entityId) { }

	public override PhysicsDebugCarTickData GetCarTickData(int entityId) { }

	public override PhysicsDebugHelicopterSubTickData GetHelicopterSubTickData(int entityId) { }

	public override PhysicsDebugHelicopterTickData GetHelicopterTickData(int entityId) { }

	public override PhysicsDebugKinematicObjectsControllerSubTickData GetKinematicObjectsControllerSubTickData(int entityId) { }

	public override PhysicsDebugKinematicObjectsControllerTickData GetKinematicObjectsControllerTickData(int entityId) { }

	public override PhysicsDebugTickData GetTickData() { }

	public override void StartNewSubTick() { }

	public override void StartNewTick(long tickIndex) { }

}

