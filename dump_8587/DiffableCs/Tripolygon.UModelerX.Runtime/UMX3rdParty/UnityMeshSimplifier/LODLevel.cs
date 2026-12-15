namespace UMX3rdParty.UnityMeshSimplifier;

public struct LODLevel
{
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("The screen relative height to use for the transition.")]
	private float screenRelativeTransitionHeight; //Field offset: 0x0
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("The width of the cross-fade transition zone (proportion to the current LOD's whole length).")]
	private float fadeTransitionWidth; //Field offset: 0x4
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("The desired quality for this level.")]
	private float quality; //Field offset: 0x8
	[SerializeField]
	[Tooltip("If all renderers and meshes under this level should be combined into one, where possible.")]
	private bool combineMeshes; //Field offset: 0xC
	[SerializeField]
	[Tooltip("If all sub-meshes should be combined into one, where possible.")]
	private bool combineSubMeshes; //Field offset: 0xD
	[SerializeField]
	[Tooltip("The renderers used in this level.")]
	private Renderer[] renderers; //Field offset: 0x10
	[SerializeField]
	[Tooltip("The skin quality to use for renderers on this level.")]
	private SkinQuality skinQuality; //Field offset: 0x18
	[SerializeField]
	[Tooltip("The shadow casting mode for renderers on this level.")]
	private ShadowCastingMode shadowCastingMode; //Field offset: 0x1C
	[SerializeField]
	[Tooltip("If renderers on this level should receive shadows.")]
	private bool receiveShadows; //Field offset: 0x20
	[SerializeField]
	[Tooltip("The motion vector generation mode for renderers on this level.")]
	private MotionVectorGenerationMode motionVectorGenerationMode; //Field offset: 0x24
	[SerializeField]
	[Tooltip("If renderers on this level should use skinned motion vectors.")]
	private bool skinnedMotionVectors; //Field offset: 0x28
	[SerializeField]
	[Tooltip("The light probe usage for renderers on this level.")]
	private LightProbeUsage lightProbeUsage; //Field offset: 0x2C
	[SerializeField]
	[Tooltip("The reflection probe usage for renderers on this level.")]
	private ReflectionProbeUsage reflectionProbeUsage; //Field offset: 0x30

	public bool CombineMeshes
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool CombineSubMeshes
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public float FadeTransitionWidth
	{
		 get { } //Length: 6
		 set { } //Length: 33
	}

	public LightProbeUsage LightProbeUsage
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public MotionVectorGenerationMode MotionVectorGenerationMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public float Quality
	{
		 get { } //Length: 6
		 set { } //Length: 33
	}

	public bool ReceiveShadows
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public ReflectionProbeUsage ReflectionProbeUsage
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Renderer[] Renderers
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public float ScreenRelativeTransitionHeight
	{
		 get { } //Length: 523
		 set { } //Length: 31
	}

	public ShadowCastingMode ShadowCastingMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool SkinnedMotionVectors
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public SkinQuality SkinQuality
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public LODLevel(float screenRelativeTransitionHeight, float fadeTransitionWidth, float quality, bool combineMeshes, bool combineSubMeshes, Renderer[] renderers) { }

	public LODLevel(float screenRelativeTransitionHeight, float quality) { }

	public LODLevel(float screenRelativeTransitionHeight, float fadeTransitionWidth, float quality, bool combineMeshes, bool combineSubMeshes) { }

	public bool get_CombineMeshes() { }

	public bool get_CombineSubMeshes() { }

	public float get_FadeTransitionWidth() { }

	public LightProbeUsage get_LightProbeUsage() { }

	public MotionVectorGenerationMode get_MotionVectorGenerationMode() { }

	public float get_Quality() { }

	public bool get_ReceiveShadows() { }

	public ReflectionProbeUsage get_ReflectionProbeUsage() { }

	public Renderer[] get_Renderers() { }

	public float get_ScreenRelativeTransitionHeight() { }

	public ShadowCastingMode get_ShadowCastingMode() { }

	public bool get_SkinnedMotionVectors() { }

	public SkinQuality get_SkinQuality() { }

	public void set_CombineMeshes(bool value) { }

	public void set_CombineSubMeshes(bool value) { }

	public void set_FadeTransitionWidth(float value) { }

	public void set_LightProbeUsage(LightProbeUsage value) { }

	public void set_MotionVectorGenerationMode(MotionVectorGenerationMode value) { }

	public void set_Quality(float value) { }

	public void set_ReceiveShadows(bool value) { }

	public void set_ReflectionProbeUsage(ReflectionProbeUsage value) { }

	public void set_Renderers(Renderer[] value) { }

	public void set_ScreenRelativeTransitionHeight(float value) { }

	public void set_ShadowCastingMode(ShadowCastingMode value) { }

	public void set_SkinnedMotionVectors(bool value) { }

	public void set_SkinQuality(SkinQuality value) { }

}

