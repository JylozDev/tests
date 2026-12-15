namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
internal struct FindNonRegisteredMeshesJob : IJobParallelForBatch
{
	public const int k_BatchSize = 128; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<EntityId> instanceIDs; //Field offset: 0x0
	[ReadOnly]
	public NativeParallelHashMap<EntityId, BatchMeshID> hashMap; //Field offset: 0x10
	[WriteOnly]
	public ParallelWriter<EntityId> outInstancesWriter; //Field offset: 0x20

	public override void Execute(int startIndex, int count) { }

}

