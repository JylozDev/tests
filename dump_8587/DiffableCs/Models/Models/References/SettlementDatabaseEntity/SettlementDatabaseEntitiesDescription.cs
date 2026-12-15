namespace Models.References.SettlementDatabaseEntity;

[BinarySerializable]
public class SettlementDatabaseEntitiesDescription
{
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<String, KinematicObjectsControllerEntityDescription>> <KinematicObjectsControllersLazy>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<String, LocationDefenseBlockDescription>> <DefenseBlocksLazy>k__BackingField; //Field offset: 0x18

	public IReadOnlyDictionary<String, LocationDefenseBlockDescription> DefenseBlocks
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<String, LocationDefenseBlockDescription>> DefenseBlocksLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<String, KinematicObjectsControllerEntityDescription> KinematicObjectsControllers
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<String, KinematicObjectsControllerEntityDescription>> KinematicObjectsControllersLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementDatabaseEntitiesDescription(Lazy<IReadOnlyDictionary`2<String, KinematicObjectsControllerEntityDescription>> kinematicObjectsControllersLazy, Lazy<IReadOnlyDictionary`2<String, LocationDefenseBlockDescription>> defenseBlocksLazy) { }

	public IReadOnlyDictionary<String, LocationDefenseBlockDescription> get_DefenseBlocks() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<String, LocationDefenseBlockDescription>> get_DefenseBlocksLazy() { }

	public IReadOnlyDictionary<String, KinematicObjectsControllerEntityDescription> get_KinematicObjectsControllers() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<String, KinematicObjectsControllerEntityDescription>> get_KinematicObjectsControllersLazy() { }

	public static SettlementDatabaseEntitiesDescription New(IReadOnlyDictionary<String, KinematicObjectsControllerEntityDescription> kinematicObjectsControllers, IReadOnlyDictionary<String, LocationDefenseBlockDescription> defenseBlocks) { }

}

