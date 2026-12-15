namespace UnityEngine;

[NativeHeader("Runtime/Export/Graphics/Graphics.bindings.h")]
public sealed class LightProbes : object
{
	public struct Hash128IntPair
	{
		internal Hash128 Hash; //Field offset: 0x0
		internal int Value; //Field offset: 0x10

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action lightProbesUpdated; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action tetrahedralizationCompleted; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action needsRetetrahedralization; //Field offset: 0x10

	public static event Action lightProbesUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public static event Action needsRetetrahedralization
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public static event Action tetrahedralizationCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	internal LightProbeOcclusion[] bakedLightOcclusion
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetBakedLightOcclusion")]
		internal get { } //Length: 249
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("SetBakedLightOcclusion")]
		internal set { } //Length: 260
	}

	public SphericalHarmonicsL2[] bakedProbes
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetBakedCoefficients")]
		 get { } //Length: 249
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("SetBakedCoefficients")]
		 set { } //Length: 260
	}

	internal Bounds boundingBox
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetBoundingBox")]
		internal get { } //Length: 148
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("SetBoundingBox")]
		internal set { } //Length: 133
	}

	public int cellCount
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetTetrahedraSize")]
		 get { } //Length: 118
	}

	public int cellCountSelf
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetTetrahedraSizeSelf")]
		 get { } //Length: 118
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Use bakedProbes instead.", True)]
	public Single[] coefficients
	{
		 get { } //Length: 50
		 set { } //Length: 3
	}

	public int count
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetLightProbeCount")]
		 get { } //Length: 118
	}

	public int countSelf
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetLightProbeCountSelf")]
		 get { } //Length: 118
	}

	internal Vector3[] hullRays
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetHullRays")]
		internal get { } //Length: 298
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("SetHullRays")]
		internal set { } //Length: 260
	}

	internal Hash128IntPair[] nonTetrahedralizedProbeSetIndexMap
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetNonTetrahedralizedProbeSetIndexMap")]
		internal get { } //Length: 249
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("SetNonTetrahedralizedProbeSetIndexMap")]
		internal set { } //Length: 260
	}

	public internal Vector3[] positions
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetLightProbePositions")]
		 get { } //Length: 298
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("SetLightProbePositions")]
		internal set { } //Length: 260
	}

	internal ProbeSetIndex[] probeSets
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetProbeSets")]
		internal get { } //Length: 249
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("SetProbeSets")]
		internal set { } //Length: 260
	}

	internal Tetrahedron[] tetrahedra
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetTetrahedra")]
		internal get { } //Length: 249
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("SetTetrahedra")]
		internal set { } //Length: 260
	}

	internal LightProbes() { }

	[CompilerGenerated]
	public static void add_lightProbesUpdated(Action value) { }

	[CompilerGenerated]
	public static void add_needsRetetrahedralization(Action value) { }

	[CompilerGenerated]
	public static void add_tetrahedralizationCompleted(Action value) { }

	[FreeFunction]
	internal static bool AreLightProbesAllowed(Renderer renderer) { }

	private static bool AreLightProbesAllowed_Injected(IntPtr renderer) { }

	public static void CalculateInterpolatedLightAndOcclusionProbes(List<Vector3> positions, List<SphericalHarmonicsL2> lightProbes, List<Vector4> occlusionProbes) { }

	public static void CalculateInterpolatedLightAndOcclusionProbes(Vector3[] positions, SphericalHarmonicsL2[] lightProbes, Vector4[] occlusionProbes) { }

	[FreeFunction]
	[NativeName("CalculateInterpolatedLightAndOcclusionProbes")]
	internal static void CalculateInterpolatedLightAndOcclusionProbes_Internal(Vector3[] positions, int positionsCount, SphericalHarmonicsL2[] lightProbes, Vector4[] occlusionProbes) { }

	private static void CalculateInterpolatedLightAndOcclusionProbes_Internal_Injected(ref ManagedSpanWrapper positions, int positionsCount, ref ManagedSpanWrapper lightProbes, ref ManagedSpanWrapper occlusionProbes) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetBakedLightOcclusion")]
	internal LightProbeOcclusion[] get_bakedLightOcclusion() { }

	private static void get_bakedLightOcclusion_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetBakedCoefficients")]
	public SphericalHarmonicsL2[] get_bakedProbes() { }

	private static void get_bakedProbes_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetBoundingBox")]
	internal Bounds get_boundingBox() { }

	private static void get_boundingBox_Injected(IntPtr _unity_self, out Bounds ret) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetTetrahedraSize")]
	public int get_cellCount() { }

	private static int get_cellCount_Injected(IntPtr _unity_self) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetTetrahedraSizeSelf")]
	public int get_cellCountSelf() { }

	private static int get_cellCountSelf_Injected(IntPtr _unity_self) { }

	public Single[] get_coefficients() { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetLightProbeCount")]
	public int get_count() { }

	private static int get_count_Injected(IntPtr _unity_self) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetLightProbeCountSelf")]
	public int get_countSelf() { }

	private static int get_countSelf_Injected(IntPtr _unity_self) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetHullRays")]
	internal Vector3[] get_hullRays() { }

	private static void get_hullRays_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetNonTetrahedralizedProbeSetIndexMap")]
	internal Hash128IntPair[] get_nonTetrahedralizedProbeSetIndexMap() { }

	private static void get_nonTetrahedralizedProbeSetIndexMap_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetLightProbePositions")]
	public Vector3[] get_positions() { }

	private static void get_positions_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetProbeSets")]
	internal ProbeSetIndex[] get_probeSets() { }

	private static void get_probeSets_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetTetrahedra")]
	internal Tetrahedron[] get_tetrahedra() { }

	private static void get_tetrahedra_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	[FreeFunction]
	[NativeName("GetLightProbeCount")]
	internal static int GetCount() { }

	[FreeFunction]
	[NativeName("GetInstantiatedLightProbesForScene")]
	public static LightProbes GetInstantiatedLightProbesForScene(Scene scene) { }

	private static IntPtr GetInstantiatedLightProbesForScene_Injected(in Scene scene) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Use GetInterpolatedProbe instead.", True)]
	public void GetInterpolatedLightProbe(Vector3 position, Renderer renderer, Single[] coefficients) { }

	[FreeFunction]
	public static void GetInterpolatedProbe(Vector3 position, Renderer renderer, out SphericalHarmonicsL2 probe) { }

	private static void GetInterpolatedProbe_Injected(in Vector3 position, IntPtr renderer, out SphericalHarmonicsL2 probe) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetLightProbePositionsSelf")]
	public Vector3[] GetPositionsSelf() { }

	private static void GetPositionsSelf_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	[FreeFunction]
	[NativeName("GetSharedLightProbesForScene")]
	public static LightProbes GetSharedLightProbesForScene(Scene scene) { }

	private static IntPtr GetSharedLightProbesForScene_Injected(in Scene scene) { }

	[RequiredByNativeCode]
	private static void Internal_CallLightProbesUpdatedFunction() { }

	[RequiredByNativeCode]
	private static void Internal_CallNeedsRetetrahedralizationFunction() { }

	[RequiredByNativeCode]
	private static void Internal_CallTetrahedralizationCompletedFunction() { }

	private static void Internal_Create(LightProbes self) { }

	[CompilerGenerated]
	public static void remove_lightProbesUpdated(Action value) { }

	[CompilerGenerated]
	public static void remove_needsRetetrahedralization(Action value) { }

	[CompilerGenerated]
	public static void remove_tetrahedralizationCompleted(Action value) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("SetBakedLightOcclusion")]
	internal void set_bakedLightOcclusion(LightProbeOcclusion[] value) { }

	private static void set_bakedLightOcclusion_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("SetBakedCoefficients")]
	public void set_bakedProbes(SphericalHarmonicsL2[] value) { }

	private static void set_bakedProbes_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("SetBoundingBox")]
	internal void set_boundingBox(Bounds value) { }

	private static void set_boundingBox_Injected(IntPtr _unity_self, in Bounds value) { }

	public void set_coefficients(Single[] value) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("SetHullRays")]
	internal void set_hullRays(Vector3[] value) { }

	private static void set_hullRays_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("SetNonTetrahedralizedProbeSetIndexMap")]
	internal void set_nonTetrahedralizedProbeSetIndexMap(Hash128IntPair[] value) { }

	private static void set_nonTetrahedralizedProbeSetIndexMap_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("SetLightProbePositions")]
	internal void set_positions(Vector3[] value) { }

	private static void set_positions_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("SetProbeSets")]
	internal void set_probeSets(ProbeSetIndex[] value) { }

	private static void set_probeSets_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("SetTetrahedra")]
	internal void set_tetrahedra(Tetrahedron[] value) { }

	private static void set_tetrahedra_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[FreeFunction(HasExplicitThis = True)]
	internal void SetBakedCoefficients_Internal(SphericalHarmonicsL2[] coefficients) { }

	private static void SetBakedCoefficients_Internal_Injected(IntPtr _unity_self, ref ManagedSpanWrapper coefficients) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("SetLightProbePositionsSelf")]
	public bool SetPositionsSelf(Vector3[] positions, bool checkForDuplicatePositions) { }

	private static bool SetPositionsSelf_Injected(IntPtr _unity_self, ref ManagedSpanWrapper positions, bool checkForDuplicatePositions) { }

	[FreeFunction]
	public static void Tetrahedralize() { }

	[FreeFunction]
	public static void TetrahedralizeAsync() { }

}

