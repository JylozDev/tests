namespace Utils.Constraints.Data;

public class ConstraintSolverData
{
	public PhysicsLinkedListData<ConstraintIslandSolverData> Islands; //Field offset: 0x10
	public Dictionary<Transform, Int32> IslandParentToId; //Field offset: 0x18
	public PhysicsLinkedListData<ConstraintHierarchyNodeData> HierarchyNodes; //Field offset: 0x20
	public PhysicsLinkedListData<AimConstraintData> AimConstraints; //Field offset: 0x28
	public PhysicsLinkedListData<PositionConstraintData> PositionConstraints; //Field offset: 0x30
	public PhysicsLinkedListData<LookAtConstraintData> LookAtConstraints; //Field offset: 0x38
	public PhysicsLinkedListLinksData Entities; //Field offset: 0x40
	public Dictionary<Transform, Int32> EntityTransformToId; //Field offset: 0x48
	public Int32[] EntityIdToJobEntitiesTransformsIndex; //Field offset: 0x50
	public Int32[] EntityIdToUseCounter; //Field offset: 0x58
	public NativeArray<ConstraintIslandData> JobIslands; //Field offset: 0x60
	public NativeArray<ConstraintHierarchyNodeData> JobHierarchyNodes; //Field offset: 0x70
	public NativeArray<AimConstraintData> JobAimConstraints; //Field offset: 0x80
	public NativeArray<PositionConstraintData> JobPositionConstraints; //Field offset: 0x90
	public NativeArray<LookAtConstraintData> JobLookAtConstraints; //Field offset: 0xA0
	public NativeArray<ConstraintEntityData> JobEntities; //Field offset: 0xB0
	public TransformAccessArray JobEntitiesTransforms; //Field offset: 0xC0
	public NativeArray<Int32> JobEntitiesTransformsIndexToEntityId; //Field offset: 0xC8

	public ConstraintSolverData() { }

}

