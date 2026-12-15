namespace Utils.Constraints.Jobs;

[BurstCompile]
public struct ConstraintSolverApplyResultJob : IJobParallelForTransform
{
	[ReadOnly]
	public NativeArray<Int32> EntitiesTransformsIndexToEntityId; //Field offset: 0x0
	[NativeDisableParallelForRestriction]
	[ReadOnly]
	public NativeArray<ConstraintEntityData> Entities; //Field offset: 0x10

	public override void Execute(int index, TransformAccess transform) { }

}

