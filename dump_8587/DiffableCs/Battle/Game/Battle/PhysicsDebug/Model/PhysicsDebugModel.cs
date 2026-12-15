namespace Game.Battle.PhysicsDebug.Model;

public class PhysicsDebugModel
{
	public bool IsEnabled; //Field offset: 0x10
	public bool IsDebugMode; //Field offset: 0x11
	public Color32 ServerColor; //Field offset: 0x14
	public Color32 ClientColor; //Field offset: 0x18
	public Color32 ViewColor; //Field offset: 0x1C
	public Material ServerMaterial; //Field offset: 0x20
	public Material ClientMaterial; //Field offset: 0x28
	public Material ViewMaterial; //Field offset: 0x30
	public int RecordIndex; //Field offset: 0x38
	public int RecordSubIndex; //Field offset: 0x3C
	public readonly List<GameObject> HiddenGameObjectsForDebugMode; //Field offset: 0x40
	public readonly List<PhysicsDebugTickData> ServerTimeline; //Field offset: 0x48
	public readonly List<PhysicsDebugTickData> ClientTimeline; //Field offset: 0x50
	public readonly List<PhysicsDebugTickData> ViewTimeline; //Field offset: 0x58
	public readonly Dictionary<Int32, PhysicsDebugCarView> SpawnedServerCars; //Field offset: 0x60
	public readonly Dictionary<Int32, PhysicsDebugCarView> SpawnedClientCars; //Field offset: 0x68
	public readonly Dictionary<Int32, PhysicsDebugCarView> SpawnedViewCars; //Field offset: 0x70
	public readonly Dictionary<Int32, PhysicsDebugHelicopterView> SpawnedServerHelicopters; //Field offset: 0x78
	public readonly Dictionary<Int32, PhysicsDebugHelicopterView> SpawnedClientHelicopters; //Field offset: 0x80
	public readonly Dictionary<Int32, PhysicsDebugHelicopterView> SpawnedViewHelicopters; //Field offset: 0x88
	public readonly Dictionary<Int32, PhysicsDebugBattleCharacterView> SpawnedServerBattleCharacters; //Field offset: 0x90
	public readonly Dictionary<Int32, PhysicsDebugBattleCharacterView> SpawnedClientBattleCharacters; //Field offset: 0x98
	public readonly Dictionary<Int32, PhysicsDebugBattleCharacterView> SpawnedViewBattleCharacters; //Field offset: 0xA0
	public readonly Dictionary<Int32, PhysicsDebugKinematicObjectsControllerView> SpawnedServerKinematicObjectsControllers; //Field offset: 0xA8
	public readonly Dictionary<Int32, PhysicsDebugKinematicObjectsControllerView> SpawnedClientKinematicObjectsControllers; //Field offset: 0xB0
	public readonly Dictionary<Int32, PhysicsDebugKinematicObjectsControllerView> SpawnedViewKinematicObjectsControllers; //Field offset: 0xB8

	public PhysicsDebugModel() { }

}

