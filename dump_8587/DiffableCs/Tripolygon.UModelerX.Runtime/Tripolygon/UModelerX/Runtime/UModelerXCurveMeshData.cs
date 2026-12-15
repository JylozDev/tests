namespace Tripolygon.UModelerX.Runtime;

public class UModelerXCurveMeshData : INotifyPropertyChanged
{
	private static int maxSegmentCount; //Field offset: 0x0
	private static int maxDiscResolution; //Field offset: 0x4
	private readonly PropertiesObject obj; //Field offset: 0x10
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x18
	[SerializeField]
	private CurveMeshType curveMeshType; //Field offset: 0x20
	[SerializeField]
	private CurveMeshType curveBaseType; //Field offset: 0x24
	[SerializeField]
	private List<CurveMeshType> curveLineType; //Field offset: 0x28
	[SerializeField]
	private bool closed; //Field offset: 0x30
	[SerializeField]
	private CurveMeshSubdivideType subdivideType; //Field offset: 0x34
	[SerializeField]
	private int subdivideSegmentCount; //Field offset: 0x38
	[SerializeField]
	private float subdivideSegmentLength; //Field offset: 0x3C
	[SerializeField]
	private CurveMeshProfileType profileType; //Field offset: 0x40
	[SerializeField]
	private float profileDiscThickness; //Field offset: 0x44
	[SerializeField]
	private int profileDiscResolution; //Field offset: 0x48
	[SerializeField]
	private bool volumeCap; //Field offset: 0x4C
	[SerializeField]
	private bool volumeSmoothSurface; //Field offset: 0x4D
	[SerializeField]
	private bool volumeFlip; //Field offset: 0x4E
	[SerializeField]
	private float volumeScale; //Field offset: 0x50
	[SerializeField]
	private float volumeTaper; //Field offset: 0x54
	[SerializeField]
	private float volumeRotation; //Field offset: 0x58
	[SerializeField]
	private float volumeTwist; //Field offset: 0x5C
	[SerializeField]
	private UModelerXCurveMesh profileCurveObject; //Field offset: 0x60
	[SerializeField]
	private int profileCurveMeshResolution; //Field offset: 0x68
	[SerializeField]
	private Mesh profileMesh; //Field offset: 0x70
	[SerializeField]
	private GameObject profileAsset; //Field offset: 0x78
	[SerializeField]
	private CurveMeshProfileMeshDirection profileMeshDirection; //Field offset: 0x80
	[SerializeField]
	private bool profileMeshDeformation; //Field offset: 0x84
	[SerializeField]
	private bool profileMeshArrayCountAuto; //Field offset: 0x85
	[SerializeField]
	private int profileMeshArrayCount; //Field offset: 0x88
	[SerializeField]
	private float profileMeshSpacing; //Field offset: 0x8C
	[SerializeField]
	private List<Vector2> profilePoints; //Field offset: 0x90
	[SerializeField]
	private List<Vector3> pointPosition; //Field offset: 0x98
	[SerializeField]
	private List<Quaternion> pointRotation; //Field offset: 0xA0
	[SerializeField]
	private List<Vector3> pointScale; //Field offset: 0xA8
	[SerializeField]
	private List<Vector3> controlPosition; //Field offset: 0xB0
	[SerializeField]
	private UMXCurveMeshUVData uvData; //Field offset: 0xB8
	[SerializeField]
	private List<Material> materials; //Field offset: 0xD8
	public Vector3[] drawUp; //Field offset: 0xE0
	public Vector3[] drawDir; //Field offset: 0xE8
	public Vector3[] drawRight; //Field offset: 0xF0

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public CurveMeshType BaseLineType
	{
		 get { } //Length: 4
		 set { } //Length: 111
	}

	public bool Closed
	{
		 get { } //Length: 5
		 set { } //Length: 134
	}

	public List<Vector3> ControlPosition
	{
		 get { } //Length: 8
	}

	public List<CurveMeshType> CurveLineType
	{
		 get { } //Length: 5
		 set { } //Length: 112
	}

	public CurveMeshType curveMeshOldType
	{
		 get { } //Length: 4
	}

	public List<Material> Materials
	{
		 get { } //Length: 8
		 set { } //Length: 115
	}

	public List<Vector3> PointPosition
	{
		 get { } //Length: 8
		 set { } //Length: 115
	}

	public List<Quaternion> PointRotation
	{
		 get { } //Length: 8
		 set { } //Length: 115
	}

	public List<Vector3> PointScale
	{
		 get { } //Length: 8
		 set { } //Length: 115
	}

	public GameObject ProfileAsset
	{
		 get { } //Length: 5
		 set { } //Length: 112
	}

	public int ProfileCurveMeshResolution
	{
		 get { } //Length: 4
		 set { } //Length: 111
	}

	public UModelerXCurveMesh ProfileCurveObject
	{
		 get { } //Length: 5
		 set { } //Length: 112
	}

	public int ProfileDiscResolution
	{
		 get { } //Length: 4
		 set { } //Length: 111
	}

	public Mesh ProfileMesh
	{
		 get { } //Length: 5
		 set { } //Length: 112
	}

	public int ProfileMeshArrayCount
	{
		 get { } //Length: 7
		 set { } //Length: 114
	}

	public bool ProfileMeshArrayCountAuto
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public bool ProfileMeshDeformation
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public CurveMeshProfileMeshDirection ProfileMeshDirection
	{
		 get { } //Length: 7
		 set { } //Length: 114
	}

	public float ProfileMeshSpacing
	{
		 get { } //Length: 9
		 set { } //Length: 116
	}

	public List<Vector2> ProfilePoints
	{
		 get { } //Length: 8
	}

	public CurveMeshProfileType ProfileType
	{
		 get { } //Length: 4
		 set { } //Length: 111
	}

	public int SubdivideSegmentCount
	{
		 get { } //Length: 4
		 set { } //Length: 111
	}

	public float SubdivideSegmentLength
	{
		 get { } //Length: 6
		 set { } //Length: 113
	}

	public CurveMeshSubdivideType SubdivideType
	{
		 get { } //Length: 4
		 set { } //Length: 111
	}

	public UMXCurveMeshUVData UVData
	{
		 get { } //Length: 25
		 set { } //Length: 134
	}

	public bool VolumeCap
	{
		 get { } //Length: 5
		 set { } //Length: 113
	}

	public bool VolumeFlip
	{
		 get { } //Length: 5
		 set { } //Length: 113
	}

	public float VolumeRotation
	{
		 get { } //Length: 6
		 set { } //Length: 113
	}

	public float VolumeScale
	{
		 get { } //Length: 6
		 set { } //Length: 113
	}

	public bool VolumeSmoothSurface
	{
		 get { } //Length: 5
		 set { } //Length: 113
	}

	public float VolumeTaper
	{
		 get { } //Length: 6
		 set { } //Length: 113
	}

	public float VolumeTwist
	{
		 get { } //Length: 6
		 set { } //Length: 565
	}

	private static UModelerXCurveMeshData() { }

	public UModelerXCurveMeshData() { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	private static Vector2[] BestPlaneProjection(IList<Vector3> vertices, int resolution, bool closed) { }

	private void BuildSpace(IList<Vector3> points, out Vector3[] xSpace, out Vector3[] ySpace, bool closed) { }

	private Vector3[] CalcPath() { }

	private static Single[] CalculateOffset(IList<Vector3> vertices) { }

	public static Vector3 CatmullRom(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, float t) { }

	private static bool CheckPointInOrOnTriangle(Vector2 a, Vector2 b, Vector2 c, Vector2 p) { }

	public int ControlPositionIndex(int control_idx) { }

	private Mesh CreateCurvedMesh(Mesh sourceMesh, Mesh resultMesh, int meshcount, Matrix4x4 tm, IList<Vector3> points, IList<Vector3> scale, IList<Quaternion> rotation, float spacing) { }

	public Mesh CreateMesh(Mesh mesh) { }

	private Mesh CreateProfiledCurveMesh(Mesh resultMesh, IList<Vector2> side, IList<Vector3> points, IList<Vector3> scale, IList<Quaternion> rotation, bool cap, bool flatnormal, bool looped) { }

	public static Vector3 CubicBezier(Vector3 p1, Vector3 c1, Vector3 p2, Vector3 c2, float t) { }

	private static int FindIndex(float pos, Single[] idx) { }

	public CurveMeshType get_BaseLineType() { }

	public bool get_Closed() { }

	public List<Vector3> get_ControlPosition() { }

	public List<CurveMeshType> get_CurveLineType() { }

	public CurveMeshType get_curveMeshOldType() { }

	public List<Material> get_Materials() { }

	public List<Vector3> get_PointPosition() { }

	public List<Quaternion> get_PointRotation() { }

	public List<Vector3> get_PointScale() { }

	public GameObject get_ProfileAsset() { }

	public int get_ProfileCurveMeshResolution() { }

	public UModelerXCurveMesh get_ProfileCurveObject() { }

	public int get_ProfileDiscResolution() { }

	public Mesh get_ProfileMesh() { }

	public int get_ProfileMeshArrayCount() { }

	public bool get_ProfileMeshArrayCountAuto() { }

	public bool get_ProfileMeshDeformation() { }

	public CurveMeshProfileMeshDirection get_ProfileMeshDirection() { }

	public float get_ProfileMeshSpacing() { }

	public List<Vector2> get_ProfilePoints() { }

	public CurveMeshProfileType get_ProfileType() { }

	public int get_SubdivideSegmentCount() { }

	public float get_SubdivideSegmentLength() { }

	public CurveMeshSubdivideType get_SubdivideType() { }

	public UMXCurveMeshUVData get_UVData() { }

	public bool get_VolumeCap() { }

	public bool get_VolumeFlip() { }

	public float get_VolumeRotation() { }

	public float get_VolumeScale() { }

	public bool get_VolumeSmoothSurface() { }

	public float get_VolumeTaper() { }

	public float get_VolumeTwist() { }

	public Vector3 GetPoint(int index, float t) { }

	public Vector3[] GetPoints() { }

	public void InsertPoint(int index, Vector3 position, CurveMeshType curveMeshType) { }

	public void InvokePropertyChangedEvent(string propertyName) { }

	public static bool IsPointInTriangle(Vector2 P, Vector2 A, Vector2 B, Vector2 C) { }

	private static bool IsPointOnLineSegment(Vector2 P, Vector2 A, Vector2 B) { }

	private static float Lean(Vector3 va, Vector3 vb, Vector3 right) { }

	private float Length(int idx1, int idx2) { }

	public int PairControlIndex(int controlPoint) { }

	public static Vector3 QuadrarticBezier(Vector3 p1, Vector3 c, Vector3 p2, float t) { }

	public static Vector3 QuadraticSpline(Vector3 p0, Vector3 p1, Vector3 p2, float t) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public void RemovePoint(int index) { }

	private static Vector3[] ResampleVertices(IList<Vector3> vertices, Single[] offset, float pathLength, int maxvertices, bool closed) { }

	private void ResetClosed(bool closed) { }

	public void ResetControlPoint() { }

	public void ResetPointRotation() { }

	public void ResetPointScale() { }

	public void set_BaseLineType(CurveMeshType value) { }

	public void set_Closed(bool value) { }

	public void set_CurveLineType(List<CurveMeshType> value) { }

	public void set_Materials(List<Material> value) { }

	public void set_PointPosition(List<Vector3> value) { }

	public void set_PointRotation(List<Quaternion> value) { }

	public void set_PointScale(List<Vector3> value) { }

	public void set_ProfileAsset(GameObject value) { }

	public void set_ProfileCurveMeshResolution(int value) { }

	public void set_ProfileCurveObject(UModelerXCurveMesh value) { }

	public void set_ProfileDiscResolution(int value) { }

	public void set_ProfileMesh(Mesh value) { }

	public void set_ProfileMeshArrayCount(int value) { }

	public void set_ProfileMeshArrayCountAuto(bool value) { }

	public void set_ProfileMeshDeformation(bool value) { }

	public void set_ProfileMeshDirection(CurveMeshProfileMeshDirection value) { }

	public void set_ProfileMeshSpacing(float value) { }

	public void set_ProfileType(CurveMeshProfileType value) { }

	public void set_SubdivideSegmentCount(int value) { }

	public void set_SubdivideSegmentLength(float value) { }

	public void set_SubdivideType(CurveMeshSubdivideType value) { }

	public void set_UVData(UMXCurveMeshUVData value) { }

	public void set_VolumeCap(bool value) { }

	public void set_VolumeFlip(bool value) { }

	public void set_VolumeRotation(float value) { }

	public void set_VolumeScale(float value) { }

	public void set_VolumeSmoothSurface(bool value) { }

	public void set_VolumeTaper(float value) { }

	public void set_VolumeTwist(float value) { }

	public void SetBaseType(CurveMeshType baseType) { }

	public void SetLineType(IList<CurveMeshType> lineTypes) { }

	public void SetPointPosition(int idx, Vector3 pos) { }

	public void SetPointPosition(IList<Vector3> points) { }

	public void SetPointRotation(int idx, Vector3 rotation) { }

	public void SetPoints(IList<Vector3> points, IList<Quaternion> rotation, IList<Vector3> scale, IList<Vector3> control) { }

	public void SetPointScale(int idx, Vector3 scale) { }

	public void SetPolygon(IList<Vector2> points) { }

	public void TranslateControlPoint(int index, Vector3 translate) { }

	public void TranslatePoint(int idx, Vector3 dv) { }

	public static Int32[] Triangulate(IList<Vector2> points, bool ccw) { }

	public static Int32[] Triangulate(IList<Vector2> points, List<Int32> polygon) { }

	private static Vector3 Up(Vector3 v1, Vector3 v2, Vector3 prev) { }

	private static int VectorSign(Vector2 P, Vector2 A, Vector2 B) { }

}

