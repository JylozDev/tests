namespace UnityEngine.UIElements;

[HelpURL("UIE-Runtime-Panel-Settings")]
public class PanelSettings : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass146_0
	{
		public Func<Vector2, Vector2> screenToPanelSpaceFunction; //Field offset: 0x10

		public <>c__DisplayClass146_0() { }

		internal Vector3 <SetScreenToPanelSpaceFunction>b__0(Vector2 p) { }

	}

	private class RuntimePanelAccess
	{
		private readonly PanelSettings m_Settings; //Field offset: 0x10
		private BaseRuntimePanel m_RuntimePanel; //Field offset: 0x18
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private bool <isTransient>k__BackingField; //Field offset: 0x20

		internal bool isInitialized
		{
			internal get { } //Length: 9
		}

		internal bool isTransient
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			internal set { } //Length: 4
		}

		internal BaseRuntimePanel panel
		{
			internal get { } //Length: 841
		}

		internal RuntimePanelAccess(PanelSettings settings) { }

		private BaseRuntimePanel CreateRelatedRuntimePanel() { }

		internal void DisposePanel() { }

		private void DisposeRelatedPanel() { }

		internal bool get_isInitialized() { }

		[CompilerGenerated]
		internal bool get_isTransient() { }

		internal BaseRuntimePanel get_panel() { }

		internal void MarkPotentiallyEmpty() { }

		[CompilerGenerated]
		internal void set_isTransient(bool value) { }

		internal void SetPanelChangeReceiver() { }

		internal void SetSortingPriority() { }

		internal void SetTargetDisplay() { }

		internal void SetTargetTexture() { }

	}

	private const int k_DefaultSortingOrder = 0; //Field offset: 0x0
	private const float k_DefaultScaleValue = 1; //Field offset: 0x0
	internal const string k_DefaultStyleSheetPath = "Packages/com.unity.ui/PackageResources/StyleSheets/Generated/Default.tss.asset"; //Field offset: 0x0
	private const float DefaultDpi = 96; //Field offset: 0x0
	[SerializeField]
	private ThemeStyleSheet themeUss; //Field offset: 0x18
	[SerializeField]
	private bool m_DisableNoThemeWarning; //Field offset: 0x20
	[SerializeField]
	private RenderTexture m_TargetTexture; //Field offset: 0x28
	[SerializeField]
	private PanelRenderMode m_RenderMode; //Field offset: 0x30
	[FormerlySerializedAs("m_WorldInputMode")]
	[SerializeField]
	private ColliderUpdateMode m_ColliderUpdateMode; //Field offset: 0x34
	[SerializeField]
	private bool m_ColliderIsTrigger; //Field offset: 0x38
	[SerializeField]
	private PanelScaleMode m_ScaleMode; //Field offset: 0x3C
	[SerializeField]
	private float m_ReferenceSpritePixelsPerUnit; //Field offset: 0x40
	[SerializeField]
	private float m_PixelsPerUnit; //Field offset: 0x44
	[SerializeField]
	private float m_Scale; //Field offset: 0x48
	[SerializeField]
	private float m_ReferenceDpi; //Field offset: 0x4C
	[SerializeField]
	private float m_FallbackDpi; //Field offset: 0x50
	[SerializeField]
	private Vector2Int m_ReferenceResolution; //Field offset: 0x54
	[SerializeField]
	private PanelScreenMatchMode m_ScreenMatchMode; //Field offset: 0x5C
	[Range(0, 1)]
	[SerializeField]
	private float m_Match; //Field offset: 0x60
	[SerializeField]
	private float m_SortingOrder; //Field offset: 0x64
	[SerializeField]
	private int m_TargetDisplay; //Field offset: 0x68
	[SerializeField]
	private BindingLogLevel m_BindingLogLevel; //Field offset: 0x6C
	[SerializeField]
	private bool m_ClearDepthStencil; //Field offset: 0x70
	[SerializeField]
	private bool m_ClearColor; //Field offset: 0x71
	[SerializeField]
	private Color m_ColorClearValue; //Field offset: 0x74
	[SerializeField]
	private uint m_VertexBudget; //Field offset: 0x84
	[SerializeField]
	private TextureSlotCount m_TextureSlotCount; //Field offset: 0x88
	private RuntimePanelAccess m_PanelAccess; //Field offset: 0x90
	internal UIDocumentList m_AttachedUIDocumentsList; //Field offset: 0x98
	[HideInInspector]
	[SerializeField]
	private DynamicAtlasSettings m_DynamicAtlasSettings; //Field offset: 0xA0
	[HideInInspector]
	[SerializeField]
	private Shader m_AtlasBlitShader; //Field offset: 0xA8
	[HideInInspector]
	[SerializeField]
	private Shader m_DefaultShader; //Field offset: 0xB0
	[HideInInspector]
	[SerializeField]
	private Shader m_RuntimeGaussianBlurShader; //Field offset: 0xB8
	[HideInInspector]
	[SerializeField]
	private Shader m_RuntimeColorEffectShader; //Field offset: 0xC0
	[HideInInspector]
	[SerializeField]
	private Shader m_SDFShader; //Field offset: 0xC8
	[HideInInspector]
	[SerializeField]
	private Shader m_BitmapShader; //Field offset: 0xD0
	[HideInInspector]
	[SerializeField]
	private Shader m_SpriteShader; //Field offset: 0xD8
	[HideInInspector]
	[SerializeField]
	internal TextAsset m_ICUDataAsset; //Field offset: 0xE0
	[SerializeField]
	public bool forceGammaRendering; //Field offset: 0xE8
	[SerializeField]
	public PanelTextSettings textSettings; //Field offset: 0xF0
	private Rect m_TargetRect; //Field offset: 0xF8
	private float m_ResolvedScale; //Field offset: 0x108
	private StyleSheet m_OldThemeUss; //Field offset: 0x110
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <ScreenDPI>k__BackingField; //Field offset: 0x118
	private IDebugPanelChangeReceiver m_PanelChangeReceiver; //Field offset: 0x120
	private Func<Vector2, Vector3> m_AssignedScreenToPanel; //Field offset: 0x128

	public BindingLogLevel bindingLogLevel
	{
		 get { } //Length: 4
		 set { } //Length: 64
	}

	public bool clearColor
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool clearDepthStencil
	{
		 get { } //Length: 5
		 set { } //Length: 627
	}

	internal bool colliderIsTrigger
	{
		internal get { } //Length: 5
		internal set { } //Length: 4
	}

	internal ColliderUpdateMode colliderUpdateMode
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	public Color colorClearValue
	{
		 get { } //Length: 11
		 set { } //Length: 8
	}

	public float depthClearValue
	{
		 get { } //Length: 9
	}

	internal bool disableNoThemeWarning
	{
		internal get { } //Length: 5
		internal set { } //Length: 4
	}

	public DynamicAtlasSettings dynamicAtlasSettings
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public float fallbackDpi
	{
		 get { } //Length: 6
		 set { } //Length: 41
	}

	internal bool isInitialized
	{
		internal get { } //Length: 22
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.VectorGraphicsModule"})]
	internal bool isTransient
	{
		internal get { } //Length: 30
		internal set { } //Length: 29
	}

	public float match
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	internal BaseRuntimePanel panel
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.VectorGraphicsModule"})]
		internal get { } //Length: 32
	}

	internal float pixelsPerUnit
	{
		internal get { } //Length: 8
		internal set { } //Length: 6
	}

	public float referenceDpi
	{
		 get { } //Length: 6
		 set { } //Length: 41
	}

	public Vector2Int referenceResolution
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public float referenceSpritePixelsPerUnit
	{
		 get { } //Length: 8
		 set { } //Length: 6
	}

	public PanelRenderMode renderMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public float scale
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public PanelScaleMode scaleMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private float ScreenDPI
	{
		[CompilerGenerated]
		private get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public PanelScreenMatchMode screenMatchMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public float sortingOrder
	{
		 get { } //Length: 6
		 set { } //Length: 68
	}

	public int targetDisplay
	{
		 get { } //Length: 4
		 set { } //Length: 58
	}

	public RenderTexture targetTexture
	{
		 get { } //Length: 5
		 set { } //Length: 93
	}

	public TextureSlotCount textureSlotCount
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public ThemeStyleSheet themeStyleSheet
	{
		 get { } //Length: 7
		 set { } //Length: 40
	}

	public uint vertexBudget
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	internal VisualElement visualTree
	{
		internal get { } //Length: 60
	}

	private PanelSettings() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.VectorGraphicsModule"})]
	internal void ApplyPanelSettings() { }

	internal void ApplySortingOrder() { }

	private void ApplyThemeStyleSheet(VisualElement root = null) { }

	internal bool AssignICUData() { }

	internal void AttachAndInsertUIDocumentToVisualTree(UIDocument uiDocument) { }

	internal void DetachUIDocument(UIDocument uiDocument) { }

	internal void DisposePanel() { }

	public BindingLogLevel get_bindingLogLevel() { }

	public bool get_clearColor() { }

	public bool get_clearDepthStencil() { }

	internal bool get_colliderIsTrigger() { }

	internal ColliderUpdateMode get_colliderUpdateMode() { }

	public Color get_colorClearValue() { }

	public float get_depthClearValue() { }

	internal bool get_disableNoThemeWarning() { }

	public DynamicAtlasSettings get_dynamicAtlasSettings() { }

	public float get_fallbackDpi() { }

	internal bool get_isInitialized() { }

	internal bool get_isTransient() { }

	public float get_match() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.VectorGraphicsModule"})]
	internal BaseRuntimePanel get_panel() { }

	internal float get_pixelsPerUnit() { }

	public float get_referenceDpi() { }

	public Vector2Int get_referenceResolution() { }

	public float get_referenceSpritePixelsPerUnit() { }

	public PanelRenderMode get_renderMode() { }

	public float get_scale() { }

	public PanelScaleMode get_scaleMode() { }

	[CompilerGenerated]
	private float get_ScreenDPI() { }

	public PanelScreenMatchMode get_screenMatchMode() { }

	public float get_sortingOrder() { }

	public int get_targetDisplay() { }

	public RenderTexture get_targetTexture() { }

	public TextureSlotCount get_textureSlotCount() { }

	public ThemeStyleSheet get_themeStyleSheet() { }

	public uint get_vertexBudget() { }

	internal VisualElement get_visualTree() { }

	internal Rect GetDisplayRect() { }

	internal IDebugPanelChangeReceiver GetPanelChangeReceiver() { }

	private void InitializeShaders() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Reset() { }

	internal float ResolveScale(Rect targetRect, float screenDpi) { }

	public void set_bindingLogLevel(BindingLogLevel value) { }

	public void set_clearColor(bool value) { }

	public void set_clearDepthStencil(bool value) { }

	internal void set_colliderIsTrigger(bool value) { }

	internal void set_colliderUpdateMode(ColliderUpdateMode value) { }

	public void set_colorClearValue(Color value) { }

	internal void set_disableNoThemeWarning(bool value) { }

	public void set_dynamicAtlasSettings(DynamicAtlasSettings value) { }

	public void set_fallbackDpi(float value) { }

	internal void set_isTransient(bool value) { }

	public void set_match(float value) { }

	internal void set_pixelsPerUnit(float value) { }

	public void set_referenceDpi(float value) { }

	public void set_referenceResolution(Vector2Int value) { }

	public void set_referenceSpritePixelsPerUnit(float value) { }

	public void set_renderMode(PanelRenderMode value) { }

	public void set_scale(float value) { }

	public void set_scaleMode(PanelScaleMode value) { }

	[CompilerGenerated]
	private void set_ScreenDPI(float value) { }

	public void set_screenMatchMode(PanelScreenMatchMode value) { }

	public void set_sortingOrder(float value) { }

	public void set_targetDisplay(int value) { }

	public void set_targetTexture(RenderTexture value) { }

	public void set_textureSlotCount(TextureSlotCount value) { }

	public void set_themeStyleSheet(ThemeStyleSheet value) { }

	public void set_vertexBudget(uint value) { }

	[Conditional("ENABLE_PROFILER")]
	public void SetPanelChangeReceiver(IDebugPanelChangeReceiver value) { }

	public void SetScreenToPanelSpaceFunction(Func<Vector2, Vector2> screenToPanelSpaceFunction) { }

	public void SetScreenToPanelSpaceFunction3D(Func<Vector2, Vector3> screenToPanelSpaceFunction) { }

	internal void UpdateScreenDPI() { }

}

