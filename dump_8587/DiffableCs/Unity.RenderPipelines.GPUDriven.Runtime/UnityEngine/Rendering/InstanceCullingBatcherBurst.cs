namespace UnityEngine.Rendering;

[BurstCompile]
internal static class InstanceCullingBatcherBurst
{
	public static class CreateDrawBatches_0000018A$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(bool implicitInstanceIndices, in NativeArray<InstanceHandle>& instances, in GPUDrivenRendererGroupData rendererData, in NativeParallelHashMap<EntityId, BatchMeshID>& batchMeshHash, in NativeParallelHashMap<EntityId, BatchMaterialID>& batchMaterialHash, in NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData>& packedMaterialDataHash, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeList<DrawRange>& drawRanges, ref NativeParallelHashMap<DrawKey, Int32>& batchHash, ref NativeList<DrawBatch>& drawBatches, ref NativeList<DrawInstance>& drawInstances) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class CreateDrawBatches_0000018A$PostfixBurstDelegate : MulticastDelegate
	{

		public CreateDrawBatches_0000018A$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(bool implicitInstanceIndices, in NativeArray<InstanceHandle>& instances, in GPUDrivenRendererGroupData rendererData, in NativeParallelHashMap<EntityId, BatchMeshID>& batchMeshHash, in NativeParallelHashMap<EntityId, BatchMaterialID>& batchMaterialHash, in NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData>& packedMaterialDataHash, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeList<DrawRange>& drawRanges, ref NativeParallelHashMap<DrawKey, Int32>& batchHash, ref NativeList<DrawBatch>& drawBatches, ref NativeList<DrawInstance>& drawInstances, AsyncCallback unnamed_param_11, object unnamed_param_12) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(bool implicitInstanceIndices, in NativeArray<InstanceHandle>& instances, in GPUDrivenRendererGroupData rendererData, in NativeParallelHashMap<EntityId, BatchMeshID>& batchMeshHash, in NativeParallelHashMap<EntityId, BatchMaterialID>& batchMaterialHash, in NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData>& packedMaterialDataHash, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeList<DrawRange>& drawRanges, ref NativeParallelHashMap<DrawKey, Int32>& batchHash, ref NativeList<DrawBatch>& drawBatches, ref NativeList<DrawInstance>& drawInstances) { }

	}

	public static class RemoveDrawInstanceIndices_00000186$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(in NativeArray<Int32>& drawInstanceIndices, ref NativeList<DrawInstance>& drawInstances, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeParallelHashMap<DrawKey, Int32>& batchHash, ref NativeList<DrawRange>& drawRanges, ref NativeList<DrawBatch>& drawBatches) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class RemoveDrawInstanceIndices_00000186$PostfixBurstDelegate : MulticastDelegate
	{

		public RemoveDrawInstanceIndices_00000186$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(in NativeArray<Int32>& drawInstanceIndices, ref NativeList<DrawInstance>& drawInstances, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeParallelHashMap<DrawKey, Int32>& batchHash, ref NativeList<DrawRange>& drawRanges, ref NativeList<DrawBatch>& drawBatches, AsyncCallback unnamed_param_6, object unnamed_param_7) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(in NativeArray<Int32>& drawInstanceIndices, ref NativeList<DrawInstance>& drawInstances, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeParallelHashMap<DrawKey, Int32>& batchHash, ref NativeList<DrawRange>& drawRanges, ref NativeList<DrawBatch>& drawBatches) { }

	}


	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	[MonoPInvokeCallback(typeof(CreateDrawBatches_0000018A$PostfixBurstDelegate))]
	public static void CreateDrawBatches(bool implicitInstanceIndices, in NativeArray<InstanceHandle>& instances, in GPUDrivenRendererGroupData rendererData, in NativeParallelHashMap<EntityId, BatchMeshID>& batchMeshHash, in NativeParallelHashMap<EntityId, BatchMaterialID>& batchMaterialHash, in NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData>& packedMaterialDataHash, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeList<DrawRange>& drawRanges, ref NativeParallelHashMap<DrawKey, Int32>& batchHash, ref NativeList<DrawBatch>& drawBatches, ref NativeList<DrawInstance>& drawInstances) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	internal static void CreateDrawBatches$BurstManaged(bool implicitInstanceIndices, in NativeArray<InstanceHandle>& instances, in GPUDrivenRendererGroupData rendererData, in NativeParallelHashMap<EntityId, BatchMeshID>& batchMeshHash, in NativeParallelHashMap<EntityId, BatchMaterialID>& batchMaterialHash, in NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData>& packedMaterialDataHash, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeList<DrawRange>& drawRanges, ref NativeParallelHashMap<DrawKey, Int32>& batchHash, ref NativeList<DrawBatch>& drawBatches, ref NativeList<DrawInstance>& drawInstances) { }

	private static DrawBatch EditDrawBatch(in DrawKey key, in SubMeshDescriptor subMeshDescriptor, NativeParallelHashMap<DrawKey, Int32> batchHash, NativeList<DrawBatch> drawBatches) { }

	private static DrawRange EditDrawRange(in RangeKey key, NativeParallelHashMap<RangeKey, Int32> rangeHash, NativeList<DrawRange> drawRanges) { }

	private static void ProcessRenderer(int i, bool implicitInstanceIndices, in GPUDrivenRendererGroupData rendererData, NativeParallelHashMap<EntityId, BatchMeshID> batchMeshHash, NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData> packedMaterialDataHash, NativeParallelHashMap<EntityId, BatchMaterialID> batchMaterialHash, NativeArray<InstanceHandle> instances, NativeList<DrawInstance> drawInstances, NativeParallelHashMap<RangeKey, Int32> rangeHash, NativeList<DrawRange> drawRanges, NativeParallelHashMap<DrawKey, Int32> batchHash, NativeList<DrawBatch> drawBatches) { }

	private static void RemoveDrawBatch(in DrawKey key, ref NativeList<DrawRange>& drawRanges, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeParallelHashMap<DrawKey, Int32>& batchHash, ref NativeList<DrawBatch>& drawBatches) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	[MonoPInvokeCallback(typeof(RemoveDrawInstanceIndices_00000186$PostfixBurstDelegate))]
	public static void RemoveDrawInstanceIndices(in NativeArray<Int32>& drawInstanceIndices, ref NativeList<DrawInstance>& drawInstances, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeParallelHashMap<DrawKey, Int32>& batchHash, ref NativeList<DrawRange>& drawRanges, ref NativeList<DrawBatch>& drawBatches) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	internal static void RemoveDrawInstanceIndices$BurstManaged(in NativeArray<Int32>& drawInstanceIndices, ref NativeList<DrawInstance>& drawInstances, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeParallelHashMap<DrawKey, Int32>& batchHash, ref NativeList<DrawRange>& drawRanges, ref NativeList<DrawBatch>& drawBatches) { }

	private static void RemoveDrawRange(in RangeKey key, ref NativeParallelHashMap<RangeKey, Int32>& rangeHash, ref NativeList<DrawRange>& drawRanges) { }

}

