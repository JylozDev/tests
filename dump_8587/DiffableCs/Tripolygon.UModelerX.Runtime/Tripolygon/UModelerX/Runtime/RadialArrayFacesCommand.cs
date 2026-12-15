namespace Tripolygon.UModelerX.Runtime;

public class RadialArrayFacesCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Int32> <>9__35_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <ExecuteCommandsImpl>b__35_0(int x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public PlaneEx planeEx; //Field offset: 0x10
		public RadialArrayFacesCommand <>4__this; //Field offset: 0xC0

		public <>c__DisplayClass31_0() { }

		internal Vector2 <ArePolygonsOverlapping>b__0(int x) { }

		internal Vector2 <ArePolygonsOverlapping>b__1(int x) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private bool <SelectFaces>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <ArrayFaceIDs>k__BackingField; //Field offset: 0x70
	private bool rotationConstraints; //Field offset: 0x78
	private Vector3 targetCenter; //Field offset: 0x7C
	private Vector3 rotationCenter; //Field offset: 0x88
	private List<Quaternion> rotations; //Field offset: 0x98
	private Dictionary<Int32, Int32> arrayVertexIDDictionary; //Field offset: 0xA0
	private Dictionary<Int32, Int32> arrayUVIDDictionary; //Field offset: 0xA8
	private Dictionary<Int32, Boolean> inheritable; //Field offset: 0xB0
	public bool IsGlue; //Field offset: 0xB8
	private Dictionary<Int32, Vector3> backupVertexPosition; //Field offset: 0xC0
	private Dictionary<Int32, Vector2> backupUVs; //Field offset: 0xC8
	private Dictionary<Int32, List`1<Int32>> backupFaceVertexIDs; //Field offset: 0xD0
	private Dictionary<Int32, List`1<Int32>> backupFaceHoleIDs; //Field offset: 0xD8
	private Dictionary<Int32, Dictionary`2<Int32, List`1<Int32>>> backupFaceHoleVertexIDs; //Field offset: 0xE0
	private Dictionary<Int32, Dictionary`2<Int32, List`1<Int32>>> backupFaceUVIDs; //Field offset: 0xE8
	private Dictionary<Int32, Dictionary`2<Int32, Dictionary`2<Int32, List`1<Int32>>>> backupFaceHoleUVIDs; //Field offset: 0xF0

	public private List<Int32> ArrayFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool SelectFaces
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RadialArrayFacesCommand() { }

	public RadialArrayFacesCommand(List<Int32> inFaceIDs, List<Quaternion> rotations, Vector3 targetCenter, Vector3 rotationCenter, bool rotationConstraints, bool bInSelectFaces = true) { }

	[CompilerGenerated]
	private PlaneEx <ExecuteCommandsImpl>b__35_1(int x) { }

	public bool ArePolygonsOverlapping(PlaneEx planeEx, List<Int32> sourceVertexIDs, List<Int32> targetVertexIDs) { }

	private void ArrayVertices(List<Int32> vertexIDs, Quaternion rotation) { }

	private void Backup() { }

	private void DuplicateUVs(List<Int32> newVertexIDs, List<Int32> uvIDs) { }

	private bool EqualNormals(IEnumerable<Int32> faceIDs) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public List<Int32> get_ArrayFaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public bool get_SelectFaces() { }

	private bool HasSeparatingAxis(Vector3 normal, List<Vector2> poly1, List<Vector2> poly2) { }

	private void Initialize() { }

	private void ProjectPolygon(List<Vector2> polygon, Vector2 axis, out float min, out float max) { }

	[CompilerGenerated]
	private void set_ArrayFaceIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_SelectFaces(bool value) { }

}

