namespace Tripolygon.UModelerX.Runtime;

public class UVAutoLayoutUnwrapCommandNew : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Int32, <>f__AnonymousType2`2<Int32, Int32>> <>9__15_1; //Field offset: 0x8
		public static Func<<>f__AnonymousType2`2<Int32, Int32>, Int32> <>9__15_2; //Field offset: 0x10
		public static Func<<>f__AnonymousType2`2<Int32, Int32>, Int32> <>9__15_3; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal <>f__AnonymousType2<Int32, Int32> <CollectiveUnwrap>b__15_1(int value, int index) { }

		internal int <CollectiveUnwrap>b__15_2(<>f__AnonymousType2<Int32, Int32> x) { }

		internal int <CollectiveUnwrap>b__15_3(<>f__AnonymousType2<Int32, Int32> x) { }

	}

	private List<Vector2> unwrappedUVs; //Field offset: 0x68
	private List<Int32> unwrappedNewUVIDs; //Field offset: 0x70
	private List<Int32> unwrappedNewsVertexIDs; //Field offset: 0x78
	private List<Int32> unwrappedLoopIDs; //Field offset: 0x80
	private List<Int32> unwrappedUVIDs; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <LoopIDs>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <HistoryFaceIDs>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private int <MaterialIndex>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private int <UVChannel>k__BackingField; //Field offset: 0xAC
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <PlacedFaceIDs>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <UnwrappedUVIDs>k__BackingField; //Field offset: 0xB8

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] HistoryFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] LoopIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public int MaterialIndex
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Int32[] PlacedFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private Int32[] UnwrappedUVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public int UVChannel
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private UVAutoLayoutUnwrapCommandNew() { }

	public UVAutoLayoutUnwrapCommandNew(UModelerXEditableMesh inModelerMesh, List<Int32> inFaceIDs, List<Int32> inHistoryFaceIDs, int inMaterialIndex) { }

	[CompilerGenerated]
	private bool <CollectiveUnwrap>b__15_0(int a) { }

	protected void CollectiveUnwrap() { }

	private void CreateUnwrapUVs() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_HistoryFaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_LoopIDs() { }

	[CompilerGenerated]
	public int get_MaterialIndex() { }

	[CompilerGenerated]
	public Int32[] get_PlacedFaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_UnwrappedUVIDs() { }

	[CompilerGenerated]
	public int get_UVChannel() { }

	private int GetNewUVID(int uvData) { }

	private void GetPlaneUVsCoord(int faceID, ref List<Vector2>& uvCoords) { }

	private Vector2 GetUVCoord(int uvData) { }

	private int NewUVID(int vertexID, Vector2 coords) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_HistoryFaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_LoopIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_MaterialIndex(int value) { }

	[CompilerGenerated]
	public void set_PlacedFaceIDs(Int32[] value) { }

	[CompilerGenerated]
	private void set_UnwrappedUVIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_UVChannel(int value) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

	protected void UpdateUnwraps() { }

}

