//Type is in global namespace

[AddComponentMenu("Wwise/Spatial Audio/AkSurfaceReflector")]
[ExecuteInEditMode]
public class AkSurfaceReflector : MonoBehaviour
{
	internal struct GeometryData
	{
		public Vector3[] vertices; //Field offset: 0x0
		public AkTriangleArray triangles; //Field offset: 0x8
		public AkAcousticSurfaceArray surfaces; //Field offset: 0x10
		public uint numVertices; //Field offset: 0x18
		public uint numTriangles; //Field offset: 0x1C
		public uint numSurfaces; //Field offset: 0x20

	}

	public static ulong INVALID_GEOMETRY_ID; //Field offset: 0x0
	[Tooltip("The mesh to send to Spatial Audio as a Geometry Set. If this GameObject has a MeshFilter component, you can leave this parameter to None to use the same mesh for Spatial Audio. Otherwise, this parameter lets you import a different mesh for Spatial Audio purposes. We recommend using a simplified mesh.")]
	public Mesh Mesh; //Field offset: 0x20
	[Tooltip("The acoustic texture per submesh. The acoustic texture represents the surface of the geometry. An acoustic texture is a set of absorption levels that will filter the sound reflected from the geometry.")]
	public AcousticTexture[] AcousticTextures; //Field offset: 0x28
	[Range(0, 1)]
	[Tooltip("The transmission loss value per submesh. The transmission loss value is a control value used to adjust sound parameters. Typically, a value of 1.0 represents total sound loss, and a value of 0.0 indicates that sound can be transmitted through the geometry without any loss. Default value : 1.0.")]
	public Single[] TransmissionLossValues; //Field offset: 0x30
	[Tooltip("Enable or disable geometric diffraction for this mesh.")]
	public bool EnableDiffraction; //Field offset: 0x38
	[Tooltip("Enable or disable geometric diffraction on boundary edges for this mesh. Boundary edges are edges that are connected to only one triangle.")]
	public bool EnableDiffractionOnBoundaryEdges; //Field offset: 0x39
	[Tooltip("[Experimental] Enable this to allow the geometry instance to be an obstacle to paths going into or through portal bounds.")]
	public bool BypassPortalSubtraction; //Field offset: 0x3A
	[Tooltip("A solid geometry instance applies transmission loss once, over its volume. A non-solid geometry instance is one where each surface is infinitely thin, applying transmission loss at each surface.")]
	public bool Solid; //Field offset: 0x3B
	[Tooltip("Set to true to set this geometry as static: a geometry that will not move nor will its properties change during gameplay. A non-static geometry will check the state of its transform and the state of its properties each frame and update the geometry in Wwise if there is a change.")]
	public bool isStatic; //Field offset: 0x3C
	private int PreviousTransformState; //Field offset: 0x40
	private int PreviousGeometryState; //Field offset: 0x44
	private int PreviousGeometryInstanceState; //Field offset: 0x48
	private bool isGeometrySetInWwise; //Field offset: 0x4C
	private AkRoom linkedRoom; //Field offset: 0x50
	private readonly Int32[] _transformStateHashCodes; //Field offset: 0x58
	private readonly Int32[] _geometryInstanceStateHashCodes; //Field offset: 0x60
	private Int32[] _geometryStateHashCodes; //Field offset: 0x68
	[FormerlySerializedAs("AcousticTexture")]
	[HideInInspector]
	[SerializeField]
	private AcousticTexture AcousticTextureInternal; //Field offset: 0x70

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public AcousticTexture AcousticTexture
	{
		 get { } //Length: 48
		 set { } //Length: 428
	}

	[Obsolete("This functionality is deprecated as of Wwise v2021.1.0 and will be removed in a future release.")]
	public Single[] OcclusionValues
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public AkSurfaceReflector() { }

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public static void AddGeometrySet(AcousticTexture acousticTexture, MeshFilter meshFilter, bool enableDiffraction, bool enableDiffractionOnBoundaryEdges, bool enableTriangles) { }

	private void Awake() { }

	public AcousticTexture get_AcousticTexture() { }

	public Single[] get_OcclusionValues() { }

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public static ulong GetAkGeometrySetID(MeshFilter meshFilter) { }

	public static void GetGeometryDataFromMesh(Mesh mesh, ref GeometryData geometryData, AcousticTexture[] acousticTextures = null, Single[] transmissionLossValues = null, string name = "") { }

	private int GetGeometryInstanceState() { }

	private int GetGeometryState() { }

	public ulong GetID() { }

	private int GetTransformState() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void RemoveGeometry() { }

	public void RemoveGeometryInstance() { }

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public static void RemoveGeometrySet(MeshFilter meshFilter) { }

	public void set_AcousticTexture(AcousticTexture value) { }

	public void set_OcclusionValues(Single[] value) { }

	public void SetGeometry() { }

	public static bool SetGeometryFromMesh(Mesh mesh, ulong geometryID, bool enableDiffraction, bool enableDiffractionOnBoundaryEdges, AcousticTexture[] acousticTextures = null, Single[] transmissionLossValues = null, string name = "") { }

	[Obsolete("This functionality is deprecated as of Wwise v2022.1.0 and will be removed in a future release.")]
	public static void SetGeometryFromMesh(Mesh mesh, Transform transform, ulong geometryID, bool enableDiffraction, bool enableDiffractionOnBoundaryEdges, bool enableTriangles, AcousticTexture[] acousticTextures = null, Single[] transmissionLossValues = null, string name = "") { }

	[Obsolete("This functionality is deprecated as of Wwise v2023.1.0 and will be removed in a future release.")]
	public static void SetGeometryFromMesh(Mesh mesh, ulong geometryID, bool enableDiffraction, bool enableDiffractionOnBoundaryEdges, bool enableTriangles, AcousticTexture[] acousticTextures = null, Single[] transmissionLossValues = null, string name = "") { }

	public void SetGeometryInstance() { }

	[Obsolete("This functionality is deprecated as of Wwise v2023.1.0 and will be removed in a future release.")]
	public static void SetGeometryInstance(ulong geometryInstanceID, ulong geometryID, Transform transform) { }

	public static void SetGeometryInstance(ulong geometryInstanceID, ulong geometryID, Transform transform, bool useForReflectionAndDiffraction, bool bypassPortalSubtraction, bool solid) { }

	private void Update() { }

	public void UpdateGeometry() { }

}

