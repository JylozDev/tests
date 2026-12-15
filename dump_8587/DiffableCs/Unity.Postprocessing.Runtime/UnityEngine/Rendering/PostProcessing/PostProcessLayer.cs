namespace UnityEngine.Rendering.PostProcessing;

[AddComponentMenu("Rendering/Post-process Layer", 1000)]
[DisallowMultipleComponent]
[ExecuteAlways]
[ImageEffectAllowedInSceneView]
[RequireComponent(typeof(Camera))]
public sealed class PostProcessLayer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<Type, PostProcessBundle>, PostProcessBundle> <>9__54_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal PostProcessBundle <UpdateBundleSortList>b__54_1(KeyValuePair<Type, PostProcessBundle> kvp) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		public PostProcessEvent evt; //Field offset: 0x10
		public List<PostProcessBundle> effects; //Field offset: 0x18

		public <>c__DisplayClass54_0() { }

		internal bool <UpdateBundleSortList>b__0(KeyValuePair<Type, PostProcessBundle> kvp) { }

		internal bool <UpdateBundleSortList>b__2(SerializedBundleRef x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_1
	{
		public string searchStr; //Field offset: 0x10

		public <>c__DisplayClass54_1() { }

		internal bool <UpdateBundleSortList>b__3(PostProcessBundle b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_2
	{
		public string typeName; //Field offset: 0x10

		public <>c__DisplayClass54_2() { }

		internal bool <UpdateBundleSortList>b__4(SerializedBundleRef b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_3
	{
		public string typeName; //Field offset: 0x10

		public <>c__DisplayClass54_3() { }

		internal bool <UpdateBundleSortList>b__5(PostProcessBundle b) { }

	}

	internal enum Antialiasing : int
	{
		None = 0,
		FastApproximateAntialiasing = 1,
		SubpixelMorphologicalAntialiasing = 2,
		TemporalAntialiasing = 3,
	}

	internal sealed class SerializedBundleRef
	{
		public string assemblyQualifiedName; //Field offset: 0x10
		public PostProcessBundle bundle; //Field offset: 0x18

		public SerializedBundleRef() { }

	}

	public Transform volumeTrigger; //Field offset: 0x20
	public LayerMask volumeLayer; //Field offset: 0x28
	public bool stopNaNPropagation; //Field offset: 0x2C
	public bool finalBlitToCameraTarget; //Field offset: 0x2D
	public Antialiasing antialiasingMode; //Field offset: 0x30
	public TemporalAntialiasing temporalAntialiasing; //Field offset: 0x38
	public SubpixelMorphologicalAntialiasing subpixelMorphologicalAntialiasing; //Field offset: 0x40
	public FastApproximateAntialiasing fastApproximateAntialiasing; //Field offset: 0x48
	public Fog fog; //Field offset: 0x50
	private Dithering dithering; //Field offset: 0x58
	public PostProcessDebugLayer debugLayer; //Field offset: 0x60
	[SerializeField]
	private PostProcessResources m_Resources; //Field offset: 0x68
	private PostProcessResources m_OldResources; //Field offset: 0x70
	[Preserve]
	[SerializeField]
	private bool m_ShowToolkit; //Field offset: 0x78
	[Preserve]
	[SerializeField]
	private bool m_ShowCustomSorter; //Field offset: 0x79
	public bool breakBeforeColorGrading; //Field offset: 0x7A
	[SerializeField]
	private List<SerializedBundleRef> m_BeforeTransparentBundles; //Field offset: 0x80
	[SerializeField]
	private List<SerializedBundleRef> m_BeforeStackBundles; //Field offset: 0x88
	[SerializeField]
	private List<SerializedBundleRef> m_AfterStackBundles; //Field offset: 0x90
	[CompilerGenerated]
	private Dictionary<PostProcessEvent, List`1<SerializedBundleRef>> <sortedBundles>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private DepthTextureMode <cameraDepthFlags>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private bool <haveBundlesBeenInited>k__BackingField; //Field offset: 0xA4
	private Dictionary<Type, PostProcessBundle> m_Bundles; //Field offset: 0xA8
	private PropertySheetFactory m_PropertySheetFactory; //Field offset: 0xB0
	private CommandBuffer m_LegacyCmdBufferBeforeReflections; //Field offset: 0xB8
	private CommandBuffer m_LegacyCmdBufferBeforeLighting; //Field offset: 0xC0
	private CommandBuffer m_LegacyCmdBufferOpaque; //Field offset: 0xC8
	private CommandBuffer m_LegacyCmdBuffer; //Field offset: 0xD0
	private Camera m_Camera; //Field offset: 0xD8
	private PostProcessRenderContext m_CurrentContext; //Field offset: 0xE0
	private LogHistogram m_LogHistogram; //Field offset: 0xE8
	private bool m_SettingsUpdateNeeded; //Field offset: 0xF0
	private bool m_IsRenderingInSceneView; //Field offset: 0xF1
	private TargetPool m_TargetPool; //Field offset: 0xF8
	private bool m_NaNKilled; //Field offset: 0x100
	private readonly List<PostProcessEffectRenderer> m_ActiveEffects; //Field offset: 0x108
	private readonly List<RenderTargetIdentifier> m_Targets; //Field offset: 0x110

	public private DepthTextureMode cameraDepthFlags
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool haveBundlesBeenInited
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private Dictionary<PostProcessEvent, List`1<SerializedBundleRef>> sortedBundles
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public PostProcessLayer() { }

	private void ApplyDefaultFlip(MaterialPropertyBlock properties) { }

	private void ApplyFlip(PostProcessRenderContext context, MaterialPropertyBlock properties) { }

	public void BakeMSVOMap(CommandBuffer cmd, Camera camera, RenderTargetIdentifier destination, Nullable<RenderTargetIdentifier> depthMap, bool invert, bool isMSAA = false) { }

	private void BuildCommandBuffers() { }

	private bool DynamicResolutionAllowsFinalBlitToCameraTarget() { }

	[CompilerGenerated]
	public DepthTextureMode get_cameraDepthFlags() { }

	[CompilerGenerated]
	public bool get_haveBundlesBeenInited() { }

	[CompilerGenerated]
	public Dictionary<PostProcessEvent, List`1<SerializedBundleRef>> get_sortedBundles() { }

	public PostProcessBundle GetBundle() { }

	public PostProcessBundle GetBundle(Type settingsType) { }

	public T GetSettings() { }

	public bool HasActiveEffects(PostProcessEvent evt, PostProcessRenderContext context) { }

	public bool HasOpaqueOnlyEffects(PostProcessRenderContext context) { }

	public void Init(PostProcessResources resources) { }

	public void InitBundles() { }

	private void InitLegacy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPostRender() { }

	private void OnPreCull() { }

	private void OnPreRender() { }

	[ImageEffectUsesCommandBuffer]
	private void OnRenderImage(RenderTexture src, RenderTexture dst) { }

	internal void OverrideSettings(List<PostProcessEffectSettings> baseSettings, float interpFactor) { }

	public void Render(PostProcessRenderContext context) { }

	private int RenderBuiltins(PostProcessRenderContext context, bool isFinalPass, int releaseTargetAfterUse = -1, int eye = -1) { }

	private int RenderEffect(PostProcessRenderContext context, bool useTempTarget = false) { }

	private void RenderFinalPass(PostProcessRenderContext context, int releaseTargetAfterUse = -1, int eye = -1) { }

	private int RenderInjectionPoint(PostProcessEvent evt, PostProcessRenderContext context, string marker, int releaseTargetAfterUse = -1) { }

	private void RenderList(List<SerializedBundleRef> list, PostProcessRenderContext context, string marker) { }

	public void RenderOpaqueOnly(PostProcessRenderContext context) { }

	private static bool RequiresInitialBlit(Camera camera, PostProcessRenderContext context) { }

	private void Reset() { }

	public void ResetHistory() { }

	[CompilerGenerated]
	private void set_cameraDepthFlags(DepthTextureMode value) { }

	[CompilerGenerated]
	private void set_haveBundlesBeenInited(bool value) { }

	[CompilerGenerated]
	private void set_sortedBundles(Dictionary<PostProcessEvent, List`1<SerializedBundleRef>> value) { }

	private void SetLegacyCameraFlags(PostProcessRenderContext context) { }

	private void SetupContext(PostProcessRenderContext context) { }

	private bool ShouldGenerateLogHistogram(PostProcessRenderContext context) { }

	private void UpdateBundleSortList(List<SerializedBundleRef> sortedList, PostProcessEvent evt) { }

	private void UpdateSrcDstForOpaqueOnly(ref int src, ref int dst, PostProcessRenderContext context, RenderTargetIdentifier cameraTarget, int opaqueOnlyEffectsRemaining) { }

	public void UpdateVolumeSystem(Camera cam, CommandBuffer cmd) { }

}

