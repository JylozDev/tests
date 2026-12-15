namespace Models.References.Physics;

public class PhysicsSceneSettingsDescription
{
	public const int SleepTicksCount = 40; //Field offset: 0x0
	public const float NarrowPhasePCMDepthAlignNormalDot = 0,98; //Field offset: 0x0
	public const float NarrowPhasePCMDepthAlignDistance = 0,001; //Field offset: 0x0
	public const float NarrowPhasePCMSamePointSqrDistance = 0,01; //Field offset: 0x0
	public const float NarrowPhasePCMLoseContactNormalDot = 0,98; //Field offset: 0x0
	public const float NarrowPhasePCMLoseContactSqrDistance = 0,0025; //Field offset: 0x0
	public const float NarrowPhasePCMLoseContactDistance = 0,05; //Field offset: 0x0
	public const int NarrowPhasePCMMaxPointsCount = 4; //Field offset: 0x0
	public const int SolverStartJointsCapacity = 32; //Field offset: 0x0
	public const int SolverStartDynamicContactsCapacity = 32; //Field offset: 0x0
	public const int SolverStartFrictionStaticContactsCapacity = 32; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly PhysicsSceneSettingsDescription <Shooter>k__BackingField; //Field offset: 0x0
	public const int SolverStartStaticContactsCapacity = 32; //Field offset: 0x0
	public const int SolverStartBodiesCapacity = 32; //Field offset: 0x0
	public const int SolverStartIslandCapacity = 8; //Field offset: 0x0
	public const float AwakeContactDistanceDiffEps = 0,01; //Field offset: 0x0
	public const float AwakeContactNormalDotDiffEps = 0,01; //Field offset: 0x0
	public const float AwakeContactPositionDiffSqrEps = 0,01; //Field offset: 0x0
	public const float AwakeContactPositionDiffEps = 0,1; //Field offset: 0x0
	public const float SleepAngularVelocitySqrThreshold = 0,0225; //Field offset: 0x0
	public const float SleepAngularVelocityThreshold = 0,15; //Field offset: 0x0
	public const float SleepLinearVelocitySqrThreshold = 0,0225; //Field offset: 0x0
	public const float SleepLinearVelocityThreshold = 0,15; //Field offset: 0x0
	public const int SolverStartContactsCapacity = 32; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly PhysicsSceneSettingsDescription <Prison>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly PhysicsSceneSettingsDescription <Hub>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly PhysicsSceneSettingsDescription <Debug>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ShapeType <PlayerShapeType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <PlayerMinLinearVelocitySqr>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <PlayerMinAngularVelocitySqr>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <ActivityThreshold>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly float <ManifoldMargin>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <NarrowPhaseMaxContactPointsForSingleManifoldQuery>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <SolverMinRestitutionVelocity>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <SolverAllowedPenetration>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <SolverStopConditionCorrectiveImpulse>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <SolverDefaultBaumgarteStabilizationErrorCorrection>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <SolverPlayersBaumgarteStabilizationErrorCorrection>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <SolverIterationsCount>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly float <RegularGridNodeSize>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly int <BakedStaticTreeStartCapacity>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly int <BakedStaticBoxShapesStartCapacity>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <BakedStaticTriangleShapesStartCapacity>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly int <BakedStaticCapsuleShapesStartCapacity>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <BakedStaticHullShapesStartCapacity>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly int <BakedStaticHullDataStartCapacity>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly int <BakedStaticBodiesStartCapacity>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly int <RuntimeStaticTreeStartCapacity>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly int <RuntimeStaticPlayerShapesStartCapacity>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private readonly int <RuntimeStaticSphereShapesStartCapacity>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly int <RuntimeStaticBoxShapesStartCapacity>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private readonly int <RuntimeStaticRoundedBoxShapesStartCapacity>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly int <RuntimeStaticTriangleShapesStartCapacity>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private readonly int <RuntimeStaticCapsuleShapesStartCapacity>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly int <RuntimeStaticHullShapesStartCapacity>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private readonly int <RuntimeStaticHullDataStartCapacity>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly int <RuntimeStaticTerrainShapesStartCapacity>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private readonly int <RuntimeStaticCompoundShapesStartCapacity>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly int <RuntimeStaticShapesLocalTransformIdsStartCapacity>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private readonly int <RuntimeStaticShapesCompoundItemsStartCapacity>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly int <RuntimeStaticBodiesStartCapacity>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private readonly int <RuntimeDynamicRegularGridItemsStartCapacity>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly int <RuntimeDynamicRegularGridLinksStartCapacity>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	private readonly int <RuntimeDynamicPlayerShapesStartCapacity>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly int <RuntimeDynamicSphereShapesStartCapacity>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	private readonly int <RuntimeDynamicBoxShapesStartCapacity>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly int <RuntimeDynamicRoundedBoxShapesStartCapacity>k__BackingField; //Field offset: 0xAC
	[CompilerGenerated]
	private readonly int <RuntimeDynamicTriangleShapesStartCapacity>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly int <RuntimeDynamicCapsuleShapesStartCapacity>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private readonly int <RuntimeDynamicHullShapesStartCapacity>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly int <RuntimeDynamicHullDataStartCapacity>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	private readonly int <RuntimeDynamicTerrainShapesStartCapacity>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly int <RuntimeDynamicCompoundShapesStartCapacity>k__BackingField; //Field offset: 0xC4
	[CompilerGenerated]
	private readonly int <RuntimeDynamicShapesLocalTransformIdsStartCapacity>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly int <RuntimeDynamicShapesCompoundItemsStartCapacity>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	private readonly int <RuntimeDynamicBodiesStartCapacity>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly int <DistanceNormalConstraintsStartCapacity>k__BackingField; //Field offset: 0xD4
	[CompilerGenerated]
	private readonly int <LinearVelocityLimitationConstraintsStartCapacity>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly int <StaticContactConstraintsStartCapacity>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	private readonly int <BroadPhaseContactsDataStartCapacity>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly int <NarrowPhaseContactsDataStartCapacity>k__BackingField; //Field offset: 0xE4
	[CompilerGenerated]
	private readonly int <NarrowPhaseContactCachesStartCapacity>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly int <IslandsStartCapacity>k__BackingField; //Field offset: 0xEC
	[CompilerGenerated]
	private readonly int <IslandBodiesStartCapacity>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly int <IslandContactsStartCapacity>k__BackingField; //Field offset: 0xF4
	[CompilerGenerated]
	private readonly IPhysicsRules <Rules>k__BackingField; //Field offset: 0xF8

	public float ActivityThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int BakedStaticBodiesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BakedStaticBoxShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BakedStaticCapsuleShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BakedStaticHullDataStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BakedStaticHullShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BakedStaticTreeStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BakedStaticTriangleShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BroadPhaseContactsDataStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public static PhysicsSceneSettingsDescription Debug
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public int DistanceNormalConstraintsStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public static PhysicsSceneSettingsDescription Hub
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public int IslandBodiesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int IslandContactsStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int IslandsStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int LinearVelocityLimitationConstraintsStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public float ManifoldMargin
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int NarrowPhaseContactCachesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int NarrowPhaseContactsDataStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int NarrowPhaseMaxContactPointsForSingleManifoldQuery
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float PlayerMinAngularVelocitySqr
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float PlayerMinLinearVelocitySqr
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public ShapeType PlayerShapeType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static PhysicsSceneSettingsDescription Prison
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public float RegularGridNodeSize
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public IPhysicsRules Rules
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int RuntimeDynamicBodiesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicBoxShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicCapsuleShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicCompoundShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicHullDataStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicHullShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicPlayerShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicRegularGridItemsStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicRegularGridLinksStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicRoundedBoxShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicShapesCompoundItemsStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicShapesLocalTransformIdsStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicSphereShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicTerrainShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeDynamicTriangleShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeStaticBodiesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeStaticBoxShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int RuntimeStaticCapsuleShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int RuntimeStaticCompoundShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeStaticHullDataStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeStaticHullShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int RuntimeStaticPlayerShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int RuntimeStaticRoundedBoxShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int RuntimeStaticShapesCompoundItemsStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeStaticShapesLocalTransformIdsStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeStaticSphereShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int RuntimeStaticTerrainShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int RuntimeStaticTreeStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int RuntimeStaticTriangleShapesStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public static PhysicsSceneSettingsDescription Shooter
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public float SolverAllowedPenetration
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SolverDefaultBaumgarteStabilizationErrorCorrection
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int SolverIterationsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float SolverMinRestitutionVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SolverPlayersBaumgarteStabilizationErrorCorrection
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SolverStopConditionCorrectiveImpulse
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int StaticContactConstraintsStartCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	private static PhysicsSceneSettingsDescription() { }

	private PhysicsSceneSettingsDescription(float manifoldMargin, ShapeType playerShapeType, int broadPhaseContactsDataStartCapacity, int islandsStartCapacity, int islandBodiesStartCapacity, int islandContactsStartCapacity, float solverMinRestitutionVelocity, float solverAllowedPenetration, float solverDefaultBaumgarteStabilizationErrorCorrection, float solverPlayersBaumgarteStabilizationErrorCorrection, int solverIterationsCount, float playerMinLinearVelocitySqr, float playerMinAngularVelocitySqr, int linearVelocityLimitationConstraintsStartCapacity, int distanceNormalConstraintsStartCapacity, float solverStopConditionCorrectiveImpulse, int staticContactConstraintsStartCapacity, float regularGridNodeSize, int narrowPhaseContactsDataStartCapacity, int narrowPhaseMaxContactPointsForSingleManifoldQuery, float activityThreshold, int narrowPhaseContactCachesStartCapacity, int bakedStaticTreeStartCapacity, int bakedStaticBoxShapesStartCapacity, int bakedStaticTriangleShapesStartCapacity, int bakedStaticCapsuleShapesStartCapacity, int bakedStaticHullShapesStartCapacity, int bakedStaticHullDataStartCapacity, int bakedStaticBodiesStartCapacity, int runtimeStaticTreeStartCapacity, int runtimeStaticPlayerShapesStartCapacity, int runtimeStaticSphereShapesStartCapacity, int runtimeStaticBoxShapesStartCapacity, int runtimeStaticRoundedBoxShapesStartCapacity, int runtimeStaticTriangleShapesStartCapacity, int runtimeStaticCapsuleShapesStartCapacity, int runtimeStaticHullShapesStartCapacity, int runtimeStaticHullDataStartCapacity, int runtimeStaticTerrainShapesStartCapacity, int runtimeStaticCompoundShapesStartCapacity, int runtimeStaticShapesLocalTransformIdsStartCapacity, int runtimeStaticShapesCompoundItemsStartCapacity, int runtimeStaticBodiesStartCapacity, int runtimeDynamicRegularGridItemsStartCapacity, int runtimeDynamicRegularGridLinksStartCapacity, int runtimeDynamicPlayerShapesStartCapacity, int runtimeDynamicSphereShapesStartCapacity, int runtimeDynamicBoxShapesStartCapacity, int runtimeDynamicRoundedBoxShapesStartCapacity, int runtimeDynamicTriangleShapesStartCapacity, int runtimeDynamicCapsuleShapesStartCapacity, int runtimeDynamicHullShapesStartCapacity, int runtimeDynamicHullDataStartCapacity, int runtimeDynamicTerrainShapesStartCapacity, int runtimeDynamicCompoundShapesStartCapacity, int runtimeDynamicShapesLocalTransformIdsStartCapacity, int runtimeDynamicShapesCompoundItemsStartCapacity, int runtimeDynamicBodiesStartCapacity, IPhysicsRules rules) { }

	[CompilerGenerated]
	public float get_ActivityThreshold() { }

	[CompilerGenerated]
	public int get_BakedStaticBodiesStartCapacity() { }

	[CompilerGenerated]
	public int get_BakedStaticBoxShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_BakedStaticCapsuleShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_BakedStaticHullDataStartCapacity() { }

	[CompilerGenerated]
	public int get_BakedStaticHullShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_BakedStaticTreeStartCapacity() { }

	[CompilerGenerated]
	public int get_BakedStaticTriangleShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_BroadPhaseContactsDataStartCapacity() { }

	[CompilerGenerated]
	public static PhysicsSceneSettingsDescription get_Debug() { }

	[CompilerGenerated]
	public int get_DistanceNormalConstraintsStartCapacity() { }

	[CompilerGenerated]
	public static PhysicsSceneSettingsDescription get_Hub() { }

	[CompilerGenerated]
	public int get_IslandBodiesStartCapacity() { }

	[CompilerGenerated]
	public int get_IslandContactsStartCapacity() { }

	[CompilerGenerated]
	public int get_IslandsStartCapacity() { }

	[CompilerGenerated]
	public int get_LinearVelocityLimitationConstraintsStartCapacity() { }

	[CompilerGenerated]
	public float get_ManifoldMargin() { }

	[CompilerGenerated]
	public int get_NarrowPhaseContactCachesStartCapacity() { }

	[CompilerGenerated]
	public int get_NarrowPhaseContactsDataStartCapacity() { }

	[CompilerGenerated]
	public int get_NarrowPhaseMaxContactPointsForSingleManifoldQuery() { }

	[CompilerGenerated]
	public float get_PlayerMinAngularVelocitySqr() { }

	[CompilerGenerated]
	public float get_PlayerMinLinearVelocitySqr() { }

	[CompilerGenerated]
	public ShapeType get_PlayerShapeType() { }

	[CompilerGenerated]
	public static PhysicsSceneSettingsDescription get_Prison() { }

	[CompilerGenerated]
	public float get_RegularGridNodeSize() { }

	[CompilerGenerated]
	public IPhysicsRules get_Rules() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicBodiesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicBoxShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicCapsuleShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicCompoundShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicHullDataStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicHullShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicPlayerShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicRegularGridItemsStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicRegularGridLinksStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicRoundedBoxShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicShapesCompoundItemsStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicShapesLocalTransformIdsStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicSphereShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicTerrainShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeDynamicTriangleShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticBodiesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticBoxShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticCapsuleShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticCompoundShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticHullDataStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticHullShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticPlayerShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticRoundedBoxShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticShapesCompoundItemsStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticShapesLocalTransformIdsStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticSphereShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticTerrainShapesStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticTreeStartCapacity() { }

	[CompilerGenerated]
	public int get_RuntimeStaticTriangleShapesStartCapacity() { }

	[CompilerGenerated]
	public static PhysicsSceneSettingsDescription get_Shooter() { }

	[CompilerGenerated]
	public float get_SolverAllowedPenetration() { }

	[CompilerGenerated]
	public float get_SolverDefaultBaumgarteStabilizationErrorCorrection() { }

	[CompilerGenerated]
	public int get_SolverIterationsCount() { }

	[CompilerGenerated]
	public float get_SolverMinRestitutionVelocity() { }

	[CompilerGenerated]
	public float get_SolverPlayersBaumgarteStabilizationErrorCorrection() { }

	[CompilerGenerated]
	public float get_SolverStopConditionCorrectiveImpulse() { }

	[CompilerGenerated]
	public int get_StaticContactConstraintsStartCapacity() { }

}

