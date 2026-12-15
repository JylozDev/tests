namespace Unity.Profiling.LowLevel.Unsafe;

[IgnoredByDeepProfiler]
[NativeHeader("Runtime/Profiler/ScriptBindings/ProfilerUnsafeUtility.bindings.h")]
[UsedByNativeCode]
public static class ProfilerUnsafeUtility
{

	[ThreadSafe]
	public static void BeginSample(IntPtr markerPtr) { }

	[ThreadSafe]
	internal static ushort CreateCategory__Unmanaged(Byte* name, int nameLen, ProfilerCategoryColor colorIndex) { }

	[ThreadSafe]
	internal static Void* CreateCounterValue__Unmanaged(out IntPtr counterPtr, Byte* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions) { }

	[ThreadSafe]
	public static IntPtr CreateMarker(string name, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	[ThreadSafe]
	internal static IntPtr CreateMarker__Unmanaged(Byte* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	private static IntPtr CreateMarker_Injected(ref ManagedSpanWrapper name, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	[ThreadSafe]
	public static void EndSample(IntPtr markerPtr) { }

	[ThreadSafe]
	public static ProfilerCategoryDescription GetCategoryDescription(ushort categoryId) { }

	private static void GetCategoryDescription_Injected(ushort categoryId, out ProfilerCategoryDescription ret) { }

	[NativeConditional("ENABLE_MEM_PROFILER")]
	[ThreadSafe(ThrowsException = False)]
	internal static IntPtr GetOrCreateMemLabel(string areaName, string objectName) { }

	[NativeConditional("ENABLE_MEM_PROFILER")]
	[ThreadSafe(ThrowsException = False)]
	internal static IntPtr GetOrCreateMemLabel__Unmanaged(Byte* areaName, int areaNameLen, Byte* objectName, int objectNameLen) { }

	private static IntPtr GetOrCreateMemLabel_Injected(ref ManagedSpanWrapper areaName, ref ManagedSpanWrapper objectName) { }

	[ThreadSafe]
	public static void SetMarkerMetadata(IntPtr markerPtr, int index, string name, byte type, byte unit) { }

	[ThreadSafe]
	internal static void SetMarkerMetadata__Unmanaged(IntPtr markerPtr, int index, Byte* name, int nameLen, byte type, byte unit) { }

	private static void SetMarkerMetadata_Injected(IntPtr markerPtr, int index, ref ManagedSpanWrapper name, byte type, byte unit) { }

	[ThreadSafe]
	public static void SingleSampleWithMetadata(IntPtr markerPtr, int metadataCount, Void* metadata) { }

	internal static string Utf8ToString(Byte* chars, int charsLen) { }

}

