namespace UnityEngine.Rendering;

public sealed class VolumeManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<ValueTuple`2<String, Type>> <>9__18_0; //Field offset: 0x8
		public static Predicate<VolumeProfile> <>9__52_0; //Field offset: 0x10
		public static Predicate<Volume> <>9__75_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal VolumeManager <.cctor>b__78_0() { }

		internal int <BuildVolumeComponentDisplayList>b__18_0(ValueTuple<String, Type> a, ValueTuple<String, Type> b) { }

		internal bool <GetVolumes>b__75_0(Volume v) { }

		internal bool <SetCustomDefaultProfiles>b__52_0(VolumeProfile x) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass62_0
	{
		public List<VolumeComponent> componentsDefaultStateList; //Field offset: 0x0

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass62_1
	{
		public VolumeComponent profileComponent; //Field offset: 0x10

		public <>c__DisplayClass62_1() { }

		internal bool <EvaluateVolumeDefaultState>b__1(VolumeComponent x) { }

	}

	private static readonly ProfilerMarker k_ProfilerMarkerInitialize; //Field offset: 0x0
	private static readonly ProfilerMarker k_ProfilerMarkerInitializeBaseTypesArray; //Field offset: 0x8
	private static readonly ProfilerMarker k_ProfilerMarkerUpdate; //Field offset: 0x10
	private static readonly ProfilerMarker k_ProfilerMarkerReplaceData; //Field offset: 0x18
	private static readonly ProfilerMarker k_ProfilerMarkerEvaluateVolumeDefaultState; //Field offset: 0x20
	private static readonly Lazy<VolumeManager> s_Instance; //Field offset: 0x28
	private static readonly Dictionary<Type, List`1<ValueTuple`2<String, Type>>> s_SupportedVolumeComponentsForRenderPipeline; //Field offset: 0x30
	[CompilerGenerated]
	private VolumeStack <stack>k__BackingField; //Field offset: 0x10
	private Type[] m_BaseComponentTypeArray; //Field offset: 0x18
	[CompilerGenerated]
	private VolumeProfile <globalDefaultProfile>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private VolumeProfile <qualityDefaultProfile>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ReadOnlyCollection<VolumeProfile> <customDefaultProfiles>k__BackingField; //Field offset: 0x30
	private readonly VolumeCollection m_VolumeCollection; //Field offset: 0x38
	private VolumeComponent[] m_ComponentsDefaultState; //Field offset: 0x40
	internal VolumeParameter[] m_ParametersDefaultState; //Field offset: 0x48
	private VolumeStack m_DefaultStack; //Field offset: 0x50
	private readonly List<VolumeStack> m_CreatedVolumeStacks; //Field offset: 0x58
	[CompilerGenerated]
	private bool <isInitialized>k__BackingField; //Field offset: 0x60

	public internal Type[] baseComponentTypeArray
	{
		 get { } //Length: 101
		internal set { } //Length: 13
	}

	[Obsolete("Please use baseComponentTypeArray instead. #from(2021.2)")]
	public IEnumerable<Type> baseComponentTypes
	{
		 get { } //Length: 101
	}

	public private ReadOnlyCollection<VolumeProfile> customDefaultProfiles
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private VolumeProfile globalDefaultProfile
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public static VolumeManager instance
	{
		 get { } //Length: 112
	}

	public private bool isInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private VolumeProfile qualityDefaultProfile
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public VolumeStack stack
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private static VolumeManager() { }

	internal VolumeManager() { }

	[CompilerGenerated]
	internal static void <EvaluateVolumeDefaultState>g__ApplyDefaultProfile|62_0(VolumeProfile profile, ref <>c__DisplayClass62_0 unnamed_param_1) { }

	private List<ValueTuple`2<String, Type>> BuildVolumeComponentDisplayList(Type[] types) { }

	[Conditional("UNITY_EDITOR")]
	public void CheckDefaultVolumeState() { }

	[Conditional("UNITY_EDITOR")]
	public void CheckStack(VolumeStack stack) { }

	private bool CheckUpdateRequired(VolumeStack stack) { }

	public VolumeStack CreateStack() { }

	private VolumeStack CreateStackInternal() { }

	public void Deinitialize() { }

	public void DestroyStack(VolumeStack stack) { }

	private void EvaluateVolumeDefaultState() { }

	public Type[] get_baseComponentTypeArray() { }

	public IEnumerable<Type> get_baseComponentTypes() { }

	[CompilerGenerated]
	public ReadOnlyCollection<VolumeProfile> get_customDefaultProfiles() { }

	[CompilerGenerated]
	public VolumeProfile get_globalDefaultProfile() { }

	public static VolumeManager get_instance() { }

	[CompilerGenerated]
	public bool get_isInitialized() { }

	[CompilerGenerated]
	public VolumeProfile get_qualityDefaultProfile() { }

	[CompilerGenerated]
	public VolumeStack get_stack() { }

	public VolumeComponent GetVolumeComponentDefaultState(Type volumeComponentType) { }

	internal List<ValueTuple`2<String, Type>> GetVolumeComponentsForDisplay(Type currentPipelineAssetType) { }

	public Volume[] GetVolumes(LayerMask layerMask) { }

	private List<Volume> GrabVolumes(LayerMask mask) { }

	public void Initialize(VolumeProfile globalDefaultVolumeProfile = null, VolumeProfile qualityDefaultVolumeProfile = null) { }

	private void InitializeBaseTypesArray(VolumeProfile globalDefaultVolumeProfile = null) { }

	internal void InitializeInternal(VolumeProfile globalDefaultVolumeProfile = null, VolumeProfile qualityDefaultVolumeProfile = null) { }

	internal void InitializeVolumeComponents() { }

	public bool IsComponentActiveInMask(LayerMask layerMask) { }

	private static bool IsVolumeRenderedByCamera(Volume volume, Camera camera) { }

	private void LoadBaseTypes(Type pipelineAssetType, VolumeProfile globalDefaultVolumeProfile = null) { }

	internal void LoadBaseTypesByDefaultVolume(Type rpType, VolumeProfile globalDefaultVolumeProfile) { }

	public void OnVolumeComponentChanged(VolumeComponent component) { }

	public void OnVolumeProfileChanged(VolumeProfile profile) { }

	private void OverrideData(VolumeStack stack, Volume volume, float interpFactor) { }

	public void Register(Volume volume) { }

	[Obsolete("Please use the Register without a given layer index. #from(6000.0)")]
	public void Register(Volume volume, int layer) { }

	internal void ReplaceData(VolumeStack stack) { }

	public void ResetMainStack() { }

	internal void set_baseComponentTypeArray(Type[] value) { }

	[CompilerGenerated]
	private void set_customDefaultProfiles(ReadOnlyCollection<VolumeProfile> value) { }

	[CompilerGenerated]
	private void set_globalDefaultProfile(VolumeProfile value) { }

	[CompilerGenerated]
	private void set_isInitialized(bool value) { }

	[CompilerGenerated]
	private void set_qualityDefaultProfile(VolumeProfile value) { }

	[CompilerGenerated]
	public void set_stack(VolumeStack value) { }

	public void SetCustomDefaultProfiles(List<VolumeProfile> profiles) { }

	public void SetGlobalDefaultProfile(VolumeProfile profile) { }

	internal void SetLayerDirty(int layer) { }

	public void SetQualityDefaultProfile(VolumeProfile profile) { }

	public void Unregister(Volume volume) { }

	[Obsolete("Please use the Register without a given layer index. #from(6000.0)")]
	public void Unregister(Volume volume, int layer) { }

	public void Update(Transform trigger, LayerMask layerMask) { }

	public void Update(VolumeStack stack, Transform trigger, LayerMask layerMask) { }

	internal void UpdateVolumeLayer(Volume volume, int prevLayer, int newLayer) { }

}

