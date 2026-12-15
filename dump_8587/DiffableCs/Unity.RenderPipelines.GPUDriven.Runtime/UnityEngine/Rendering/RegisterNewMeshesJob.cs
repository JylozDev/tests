namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
internal struct RegisterNewMeshesJob : IJobParallelFor
{
	public const int k_BatchSize = 128; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<EntityId> instanceIDs; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<BatchMeshID> batchIDs; //Field offset: 0x10
	[WriteOnly]
	public ParallelWriter<EntityId, BatchMeshID> hashMap; //Field offset: 0x20

	public override void Execute(int index) { }

}

