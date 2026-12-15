namespace Tripolygon.UModelerX.Runtime;

public class FollowInstantCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public Vector3 v0; //Field offset: 0x10
		public Vector3 v1; //Field offset: 0x1C

		public <>c__DisplayClass18_0() { }

		internal bool <ModifyVertices>b__0(Vector3 x) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private Int32[] <PathVertexIDs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private int <ProfileFaceID>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private bool <IsOpenPath>k__BackingField; //Field offset: 0x6C
	private Vector3 followStartPoint; //Field offset: 0x70

	public private bool IsOpenPath
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Int32[] PathVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int ProfileFaceID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public FollowInstantCommand() { }

	public FollowInstantCommand(List<Int32> pathVertices, int profileFaceID, bool isOpenPath) { }

	private void Calculate(List<Vector3> path, out List<PlaneEx>& planes, out List<Vector3>& directions) { }

	private void CreateNewFaces(List<List`1<Int32>> newVerticesGroup) { }

	private List<List`1<Int32>> CreateNewVertices(List<Vector3> sourcePosition, List<PlaneEx> planes, List<Vector3> path, int idx) { }

	private void CreateVerticesBackward(List<List`1<Int32>> newFaces, List<Vector3> sourcePosition, List<PlaneEx> planes, List<Vector3> path, Vector3 pos, int currIndex) { }

	private void CreateVerticesForward(List<List`1<Int32>> newFaces, List<Vector3> sourcePosition, List<PlaneEx> planes, List<Vector3> path, Vector3 pos, int currIndex) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public bool get_IsOpenPath() { }

	[CompilerGenerated]
	public Int32[] get_PathVertexIDs() { }

	[CompilerGenerated]
	public int get_ProfileFaceID() { }

	private List<Vector3> GetOptimalPath(out int nearestVertexIndex) { }

	private void ModifyVertices(List<Vector3> sourcePosition, Vector3 planeNormal, Vector3 pathDirection) { }

	[CompilerGenerated]
	private void set_IsOpenPath(bool value) { }

	[CompilerGenerated]
	public void set_PathVertexIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_ProfileFaceID(int value) { }

}

