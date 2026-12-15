namespace UnityEngine.Rendering.Universal;

[AddComponentMenu("Rendering/2D/Shadow Caster 2D")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[MovedFrom(False, "UnityEngine.Experimental.Rendering.Universal", "com.unity.render-pipelines.universal", null)]
public class ShadowCaster2D : ShadowCasterGroup2D, ISerializationCallbackReceiver
{
	public enum ComponentVersions : int
	{
		Version_Unserialized = 0,
		Version_1 = 1,
		Version_2 = 2,
		Version_3 = 3,
		Version_4 = 4,
		Version_5 = 5,
	}

	public enum EdgeProcessing : int
	{
		None = 0,
		Clipping = 1,
	}

	internal enum ShadowCastingOptions : int
	{
		SelfShadow = 0,
		CastShadow = 1,
		CastAndSelfShadow = 2,
		NoShadow = 3,
	}

	public enum ShadowCastingSources : int
	{
		None = 0,
		ShapeEditor = 1,
		ShapeProvider = 2,
	}

	private const ComponentVersions k_CurrentComponentVersion = 5; //Field offset: 0x0
	[SerializeField]
	private ComponentVersions m_ComponentVersion; //Field offset: 0x30
	[SerializeField]
	private bool m_HasRenderer; //Field offset: 0x34
	[SerializeField]
	private bool m_UseRendererSilhouette; //Field offset: 0x35
	[SerializeField]
	private bool m_CastsShadows; //Field offset: 0x36
	[SerializeField]
	private bool m_SelfShadows; //Field offset: 0x37
	[Range(0, 1)]
	[SerializeField]
	private float m_AlphaCutoff; //Field offset: 0x38
	[SerializeField]
	private Int32[] m_ApplyToSortingLayers; //Field offset: 0x40
	[SerializeField]
	private Vector3[] m_ShapePath; //Field offset: 0x48
	[SerializeField]
	private int m_ShapePathHash; //Field offset: 0x50
	[SerializeField]
	private int m_InstanceId; //Field offset: 0x54
	[SerializeField]
	private Component m_ShadowShape2DComponent; //Field offset: 0x58
	[SerializeReference]
	private ShadowShape2DProvider m_ShadowShape2DProvider; //Field offset: 0x60
	[SerializeField]
	private ShadowCastingSources m_ShadowCastingSource; //Field offset: 0x68
	[SerializeField]
	internal ShadowMesh2D m_ShadowMesh; //Field offset: 0x70
	[SerializeField]
	private ShadowCastingOptions m_CastingOption; //Field offset: 0x78
	[SerializeField]
	internal float m_PreviousTrimEdge; //Field offset: 0x7C
	[SerializeField]
	internal int m_PreviousEdgeProcessing; //Field offset: 0x80
	[SerializeField]
	internal int m_PreviousShadowCastingSource; //Field offset: 0x84
	[SerializeField]
	internal Component m_PreviousShadowShape2DSource; //Field offset: 0x88
	internal ShadowCasterGroup2D m_ShadowCasterGroup; //Field offset: 0x90
	internal ShadowCasterGroup2D m_PreviousShadowCasterGroup; //Field offset: 0x98
	internal bool m_ForceShadowMeshRebuild; //Field offset: 0xA0
	private int m_PreviousShadowGroup; //Field offset: 0xA4
	private bool m_PreviousCastsShadows; //Field offset: 0xA8
	private int m_PreviousPathHash; //Field offset: 0xAC
	private int m_SpriteMaterialCount; //Field offset: 0xB0
	internal Vector3 m_CachedPosition; //Field offset: 0xB4
	internal Vector3 m_CachedLossyScale; //Field offset: 0xC0
	internal Quaternion m_CachedRotation; //Field offset: 0xCC
	internal Matrix4x4 m_CachedShadowMatrix; //Field offset: 0xDC
	internal Matrix4x4 m_CachedInverseShadowMatrix; //Field offset: 0x11C
	internal Matrix4x4 m_CachedLocalToWorldMatrix; //Field offset: 0x15C

	public float alphaCutoff
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public BoundingSphere boundingSphere
	{
		 get { } //Length: 33
	}

	public ShadowCastingOptions castingOption
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool castsShadows
	{
		 get { } //Length: 17
		 set { } //Length: 58
	}

	internal EdgeProcessing edgeProcessing
	{
		internal get { } //Length: 26
		internal set { } //Length: 26
	}

	public Mesh mesh
	{
		 get { } //Length: 27
	}

	public bool selfShadows
	{
		 get { } //Length: 17
		 set { } //Length: 59
	}

	internal ShadowCastingSources shadowCastingSource
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	internal Component shadowShape2DComponent
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	internal ShadowShape2DProvider shadowShape2DProvider
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	public Vector3[] shapePath
	{
		 get { } //Length: 5
	}

	internal int shapePathHash
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	internal int spriteMaterialCount
	{
		internal get { } //Length: 7
	}

	public float trimEdge
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	[Obsolete("useRendererSilhouette is obsolete and no longer has any effect. To achieve similar behavior, add a ShadowCaster2D component to an empty parent GameObject. #from(2023.1)")]
	public bool useRendererSilhouette
	{
		 get { } //Length: 14
		 set { } //Length: 4
	}

	public ShadowCaster2D() { }

	private void Awake() { }

	internal virtual void CacheValues() { }

	public float get_alphaCutoff() { }

	public BoundingSphere get_boundingSphere() { }

	public ShadowCastingOptions get_castingOption() { }

	public bool get_castsShadows() { }

	internal EdgeProcessing get_edgeProcessing() { }

	public Mesh get_mesh() { }

	public bool get_selfShadows() { }

	internal ShadowCastingSources get_shadowCastingSource() { }

	internal Component get_shadowShape2DComponent() { }

	internal ShadowShape2DProvider get_shadowShape2DProvider() { }

	public Vector3[] get_shapePath() { }

	internal int get_shapePathHash() { }

	internal int get_spriteMaterialCount() { }

	public float get_trimEdge() { }

	public bool get_useRendererSilhouette() { }

	internal bool IsLit(Light2D light) { }

	internal bool IsShadowedLayer(int layer) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	public void set_alphaCutoff(float value) { }

	public void set_castingOption(ShadowCastingOptions value) { }

	public void set_castsShadows(bool value) { }

	internal void set_edgeProcessing(EdgeProcessing value) { }

	public void set_selfShadows(bool value) { }

	internal void set_shadowCastingSource(ShadowCastingSources value) { }

	internal void set_shadowShape2DComponent(Component value) { }

	internal void set_shadowShape2DProvider(ShadowShape2DProvider value) { }

	internal void set_shapePathHash(int value) { }

	public void set_trimEdge(float value) { }

	public void set_useRendererSilhouette(bool value) { }

	private static Int32[] SetDefaultSortingLayers() { }

	private void SetShadowShape(ShadowMesh2D shadowMesh) { }

	public void Update() { }

}

