namespace UnityEngine.Rendering;

[BurstCompile]
internal static class InstanceDataSystemBurst
{
	public static class FreeInstances_000002A0$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(in ReadOnly<InstanceHandle> instances, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class FreeInstances_000002A0$PostfixBurstDelegate : MulticastDelegate
	{

		public FreeInstances_000002A0$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(in ReadOnly<InstanceHandle> instances, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash, AsyncCallback unnamed_param_6, object unnamed_param_7) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(in ReadOnly<InstanceHandle> instances, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

	}

	public static class FreeRendererGroupInstances_0000029F$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(in ReadOnly<EntityId> rendererGroupsID, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class FreeRendererGroupInstances_0000029F$PostfixBurstDelegate : MulticastDelegate
	{

		public FreeRendererGroupInstances_0000029F$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(in ReadOnly<EntityId> rendererGroupsID, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash, AsyncCallback unnamed_param_6, object unnamed_param_7) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(in ReadOnly<EntityId> rendererGroupsID, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

	}

	public static class ReallocateInstances_0000029E$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(bool implicitInstanceIndices, in NativeArray<EntityId>& rendererGroupIDs, in NativeArray<GPUDrivenPackedRendererData>& packedRendererData, in NativeArray<Int32>& instanceOffsets, in NativeArray<Int32>& instanceCounts, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeArray<InstanceHandle>& instances, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class ReallocateInstances_0000029E$PostfixBurstDelegate : MulticastDelegate
	{

		public ReallocateInstances_0000029E$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(bool implicitInstanceIndices, in NativeArray<EntityId>& rendererGroupIDs, in NativeArray<GPUDrivenPackedRendererData>& packedRendererData, in NativeArray<Int32>& instanceOffsets, in NativeArray<Int32>& instanceCounts, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeArray<InstanceHandle>& instances, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash, AsyncCallback unnamed_param_11, object unnamed_param_12) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(bool implicitInstanceIndices, in NativeArray<EntityId>& rendererGroupIDs, in NativeArray<GPUDrivenPackedRendererData>& packedRendererData, in NativeArray<Int32>& instanceOffsets, in NativeArray<Int32>& instanceCounts, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeArray<InstanceHandle>& instances, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

	}


	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	[MonoPInvokeCallback(typeof(FreeInstances_000002A0$PostfixBurstDelegate))]
	public static void FreeInstances(in ReadOnly<InstanceHandle> instances, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	internal static void FreeInstances$BurstManaged(in ReadOnly<InstanceHandle> instances, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	[MonoPInvokeCallback(typeof(FreeRendererGroupInstances_0000029F$PostfixBurstDelegate))]
	public static void FreeRendererGroupInstances(in ReadOnly<EntityId> rendererGroupsID, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	internal static void FreeRendererGroupInstances$BurstManaged(in ReadOnly<EntityId> rendererGroupsID, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	[MonoPInvokeCallback(typeof(ReallocateInstances_0000029E$PostfixBurstDelegate))]
	public static void ReallocateInstances(bool implicitInstanceIndices, in NativeArray<EntityId>& rendererGroupIDs, in NativeArray<GPUDrivenPackedRendererData>& packedRendererData, in NativeArray<Int32>& instanceOffsets, in NativeArray<Int32>& instanceCounts, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeArray<InstanceHandle>& instances, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	internal static void ReallocateInstances$BurstManaged(bool implicitInstanceIndices, in NativeArray<EntityId>& rendererGroupIDs, in NativeArray<GPUDrivenPackedRendererData>& packedRendererData, in NativeArray<Int32>& instanceOffsets, in NativeArray<Int32>& instanceCounts, ref InstanceAllocators instanceAllocators, ref CPUInstanceData instanceData, ref CPUPerCameraInstanceData perCameraInstanceData, ref CPUSharedInstanceData sharedInstanceData, ref NativeArray<InstanceHandle>& instances, ref NativeParallelMultiHashMap<Int32, InstanceHandle>& rendererGroupInstanceMultiHash) { }

}

