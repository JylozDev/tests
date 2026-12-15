namespace Models.Models.PhysicsDebug.Data;

public class PhysicsDebugTickData
{
	public long TickIndex; //Field offset: 0x10
	public readonly Dictionary<Int32, PhysicsDebugCarTickData> Cars; //Field offset: 0x18
	public readonly Dictionary<Int32, PhysicsDebugHelicopterTickData> Helicopters; //Field offset: 0x20
	public readonly Dictionary<Int32, PhysicsDebugBattleCharacterTickData> BattleCharacters; //Field offset: 0x28
	public readonly Dictionary<Int32, PhysicsDebugKinematicObjectsControllerTickData> KinematicObjectsControllers; //Field offset: 0x30

	public PhysicsDebugTickData() { }

	public void Clear() { }

	public PhysicsDebugTickData Copy() { }

}

