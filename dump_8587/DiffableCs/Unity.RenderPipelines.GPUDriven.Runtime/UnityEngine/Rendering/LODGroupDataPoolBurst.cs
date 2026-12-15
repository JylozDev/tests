namespace UnityEngine.Rendering;

[BurstCompile]
internal static class LODGroupDataPoolBurst
{
	public static class AllocateOrGetLODGroupDataInstances_000002F1$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static int Invoke(in NativeArray<EntityId>& lodGroupsID, ref NativeList<LODGroupData>& lodGroupsData, ref NativeList<LODGroupCullingData>& lodGroupCullingData, ref NativeParallelHashMap<Int32, GPUInstanceIndex>& lodGroupDataHash, ref NativeList<GPUInstanceIndex>& freeLODGroupDataHandles, ref NativeArray<GPUInstanceIndex>& lodGroupInstances) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class AllocateOrGetLODGroupDataInstances_000002F1$PostfixBurstDelegate : MulticastDelegate
	{

		public AllocateOrGetLODGroupDataInstances_000002F1$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(in NativeArray<EntityId>& lodGroupsID, ref NativeList<LODGroupData>& lodGroupsData, ref NativeList<LODGroupCullingData>& lodGroupCullingData, ref NativeParallelHashMap<Int32, GPUInstanceIndex>& lodGroupDataHash, ref NativeList<GPUInstanceIndex>& freeLODGroupDataHandles, ref NativeArray<GPUInstanceIndex>& lodGroupInstances, AsyncCallback unnamed_param_6, object unnamed_param_7) { }

		public override int EndInvoke(IAsyncResult unnamed_param_0) { }

		public override int Invoke(in NativeArray<EntityId>& lodGroupsID, ref NativeList<LODGroupData>& lodGroupsData, ref NativeList<LODGroupCullingData>& lodGroupCullingData, ref NativeParallelHashMap<Int32, GPUInstanceIndex>& lodGroupDataHash, ref NativeList<GPUInstanceIndex>& freeLODGroupDataHandles, ref NativeArray<GPUInstanceIndex>& lodGroupInstances) { }

	}

	public static class FreeLODGroupData_000002F0$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static int Invoke(in NativeArray<EntityId>& destroyedLODGroupsID, ref NativeList<LODGroupData>& lodGroupsData, ref NativeParallelHashMap<Int32, GPUInstanceIndex>& lodGroupDataHash, ref NativeList<GPUInstanceIndex>& freeLODGroupDataHandles) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class FreeLODGroupData_000002F0$PostfixBurstDelegate : MulticastDelegate
	{

		public FreeLODGroupData_000002F0$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(in NativeArray<EntityId>& destroyedLODGroupsID, ref NativeList<LODGroupData>& lodGroupsData, ref NativeParallelHashMap<Int32, GPUInstanceIndex>& lodGroupDataHash, ref NativeList<GPUInstanceIndex>& freeLODGroupDataHandles, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public override int EndInvoke(IAsyncResult unnamed_param_0) { }

		public override int Invoke(in NativeArray<EntityId>& destroyedLODGroupsID, ref NativeList<LODGroupData>& lodGroupsData, ref NativeParallelHashMap<Int32, GPUInstanceIndex>& lodGroupDataHash, ref NativeList<GPUInstanceIndex>& freeLODGroupDataHandles) { }

	}


	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	[MonoPInvokeCallback(typeof(AllocateOrGetLODGroupDataInstances_000002F1$PostfixBurstDelegate))]
	public static int AllocateOrGetLODGroupDataInstances(in NativeArray<EntityId>& lodGroupsID, ref NativeList<LODGroupData>& lodGroupsData, ref NativeList<LODGroupCullingData>& lodGroupCullingData, ref NativeParallelHashMap<Int32, GPUInstanceIndex>& lodGroupDataHash, ref NativeList<GPUInstanceIndex>& freeLODGroupDataHandles, ref NativeArray<GPUInstanceIndex>& lodGroupInstances) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	internal static int AllocateOrGetLODGroupDataInstances$BurstManaged(in NativeArray<EntityId>& lodGroupsID, ref NativeList<LODGroupData>& lodGroupsData, ref NativeList<LODGroupCullingData>& lodGroupCullingData, ref NativeParallelHashMap<Int32, GPUInstanceIndex>& lodGroupDataHash, ref NativeList<GPUInstanceIndex>& freeLODGroupDataHandles, ref NativeArray<GPUInstanceIndex>& lodGroupInstances) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	[MonoPInvokeCallback(typeof(FreeLODGroupData_000002F0$PostfixBurstDelegate))]
	public static int FreeLODGroupData(in NativeArray<EntityId>& destroyedLODGroupsID, ref NativeList<LODGroupData>& lodGroupsData, ref NativeParallelHashMap<Int32, GPUInstanceIndex>& lodGroupDataHash, ref NativeList<GPUInstanceIndex>& freeLODGroupDataHandles) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	internal static int FreeLODGroupData$BurstManaged(in NativeArray<EntityId>& destroyedLODGroupsID, ref NativeList<LODGroupData>& lodGroupsData, ref NativeParallelHashMap<Int32, GPUInstanceIndex>& lodGroupDataHash, ref NativeList<GPUInstanceIndex>& freeLODGroupDataHandles) { }

}

