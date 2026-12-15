namespace Tripolygon.UModelerX.Runtime;

public class UVLSCMUnwrapCommand : UVPositionCommand
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<Int32, Int32>, Int32> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <OnExecute>b__0_0(KeyValuePair<Int32, Int32> a) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x78
	[SerializeField]
	private List<Vector2> uvs; //Field offset: 0x80
	[SerializeField]
	private List<Int32> loopIDs; //Field offset: 0x88
	private Dictionary<Int32, Int32> uvID2VertexIndex; //Field offset: 0x90
	private Dictionary<Int32, List`1<Int32>> vertexIndex2LoopIDs; //Field offset: 0x98
	private List<Vector3> vertices; //Field offset: 0xA0
	private List<Int32> triangles; //Field offset: 0xA8
	private List<Int32> uvIDs; //Field offset: 0xB0

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<Vector2> UVs
	{
		 get { } //Length: 8
	}

	private UVLSCMUnwrapCommand() { }

	public UVLSCMUnwrapCommand(UModelerXEditableMesh modelerMesh, IEnumerable<Int32> inSelectedFaceIDs, int uvChannel) { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	public List<Vector2> get_UVs() { }

	private void Initailize() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	public virtual bool Verify() { }

}

