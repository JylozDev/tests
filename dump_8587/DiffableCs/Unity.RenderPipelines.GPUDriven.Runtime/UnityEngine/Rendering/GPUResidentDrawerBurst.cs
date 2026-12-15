namespace UnityEngine.Rendering;

[BurstCompile]
internal static class GPUResidentDrawerBurst
{
	public static class ClassifyMaterials_000000E8$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(in NativeArray<EntityId>& materialIDs, in ReadOnly<EntityId, BatchMaterialID> batchMaterialHash, ref NativeList<EntityId>& supportedMaterialIDs, ref NativeList<EntityId>& unsupportedMaterialIDs, ref NativeList<GPUDrivenPackedMaterialData>& supportedPackedMaterialDatas) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class ClassifyMaterials_000000E8$PostfixBurstDelegate : MulticastDelegate
	{

		public ClassifyMaterials_000000E8$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(in NativeArray<EntityId>& materialIDs, in ReadOnly<EntityId, BatchMaterialID> batchMaterialHash, ref NativeList<EntityId>& supportedMaterialIDs, ref NativeList<EntityId>& unsupportedMaterialIDs, ref NativeList<GPUDrivenPackedMaterialData>& supportedPackedMaterialDatas, AsyncCallback unnamed_param_5, object unnamed_param_6) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(in NativeArray<EntityId>& materialIDs, in ReadOnly<EntityId, BatchMaterialID> batchMaterialHash, ref NativeList<EntityId>& supportedMaterialIDs, ref NativeList<EntityId>& unsupportedMaterialIDs, ref NativeList<GPUDrivenPackedMaterialData>& supportedPackedMaterialDatas) { }

	}

	public static class FindUnsupportedRenderers_000000E9$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(in NativeArray<EntityId>& unsupportedMaterials, in ReadOnly<SmallEntityIdArray> materialIDArrays, in ReadOnly<EntityId> rendererGroups, ref NativeList<EntityId>& unsupportedRenderers) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class FindUnsupportedRenderers_000000E9$PostfixBurstDelegate : MulticastDelegate
	{

		public FindUnsupportedRenderers_000000E9$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(in NativeArray<EntityId>& unsupportedMaterials, in ReadOnly<SmallEntityIdArray> materialIDArrays, in ReadOnly<EntityId> rendererGroups, ref NativeList<EntityId>& unsupportedRenderers, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(in NativeArray<EntityId>& unsupportedMaterials, in ReadOnly<SmallEntityIdArray> materialIDArrays, in ReadOnly<EntityId> rendererGroups, ref NativeList<EntityId>& unsupportedRenderers) { }

	}

	public static class GetMaterialsWithChangedPackedMaterial_000000EA$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(in NativeArray<EntityId>& materialIDs, in NativeArray<GPUDrivenPackedMaterialData>& packedMaterialDatas, in ReadOnly<EntityId, GPUDrivenPackedMaterialData> packedMaterialHash, ref NativeHashSet<EntityId>& filteredMaterials) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class GetMaterialsWithChangedPackedMaterial_000000EA$PostfixBurstDelegate : MulticastDelegate
	{

		public GetMaterialsWithChangedPackedMaterial_000000EA$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(in NativeArray<EntityId>& materialIDs, in NativeArray<GPUDrivenPackedMaterialData>& packedMaterialDatas, in ReadOnly<EntityId, GPUDrivenPackedMaterialData> packedMaterialHash, ref NativeHashSet<EntityId>& filteredMaterials, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(in NativeArray<EntityId>& materialIDs, in NativeArray<GPUDrivenPackedMaterialData>& packedMaterialDatas, in ReadOnly<EntityId, GPUDrivenPackedMaterialData> packedMaterialHash, ref NativeHashSet<EntityId>& filteredMaterials) { }

	}


	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	[MonoPInvokeCallback(typeof(ClassifyMaterials_000000E8$PostfixBurstDelegate))]
	public static void ClassifyMaterials(in NativeArray<EntityId>& materialIDs, in ReadOnly<EntityId, BatchMaterialID> batchMaterialHash, ref NativeList<EntityId>& supportedMaterialIDs, ref NativeList<EntityId>& unsupportedMaterialIDs, ref NativeList<GPUDrivenPackedMaterialData>& supportedPackedMaterialDatas) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	internal static void ClassifyMaterials$BurstManaged(in NativeArray<EntityId>& materialIDs, in ReadOnly<EntityId, BatchMaterialID> batchMaterialHash, ref NativeList<EntityId>& supportedMaterialIDs, ref NativeList<EntityId>& unsupportedMaterialIDs, ref NativeList<GPUDrivenPackedMaterialData>& supportedPackedMaterialDatas) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	[MonoPInvokeCallback(typeof(FindUnsupportedRenderers_000000E9$PostfixBurstDelegate))]
	public static void FindUnsupportedRenderers(in NativeArray<EntityId>& unsupportedMaterials, in ReadOnly<SmallEntityIdArray> materialIDArrays, in ReadOnly<EntityId> rendererGroups, ref NativeList<EntityId>& unsupportedRenderers) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	internal static void FindUnsupportedRenderers$BurstManaged(in NativeArray<EntityId>& unsupportedMaterials, in ReadOnly<SmallEntityIdArray> materialIDArrays, in ReadOnly<EntityId> rendererGroups, ref NativeList<EntityId>& unsupportedRenderers) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	[MonoPInvokeCallback(typeof(GetMaterialsWithChangedPackedMaterial_000000EA$PostfixBurstDelegate))]
	public static void GetMaterialsWithChangedPackedMaterial(in NativeArray<EntityId>& materialIDs, in NativeArray<GPUDrivenPackedMaterialData>& packedMaterialDatas, in ReadOnly<EntityId, GPUDrivenPackedMaterialData> packedMaterialHash, ref NativeHashSet<EntityId>& filteredMaterials) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = OptimizeFor::Performance (1))]
	internal static void GetMaterialsWithChangedPackedMaterial$BurstManaged(in NativeArray<EntityId>& materialIDs, in NativeArray<GPUDrivenPackedMaterialData>& packedMaterialDatas, in ReadOnly<EntityId, GPUDrivenPackedMaterialData> packedMaterialHash, ref NativeHashSet<EntityId>& filteredMaterials) { }

}

