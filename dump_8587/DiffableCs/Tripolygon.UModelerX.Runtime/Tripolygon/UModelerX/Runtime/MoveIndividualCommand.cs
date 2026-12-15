namespace Tripolygon.UModelerX.Runtime;

public class MoveIndividualCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public MoveIndividualCommand <>4__this; //Field offset: 0x18
		public object lockFaceList; //Field offset: 0x20
		public HashSet<Int32> facesList; //Field offset: 0x28
		public Int32[] collectFaceIDs; //Field offset: 0x30
		public Vector3 averageNormal; //Field offset: 0x38
		public HashSet<Int32> selectedFaceHash; //Field offset: 0x48

		public <>c__DisplayClass40_0() { }

		internal void <InitTransform>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

		internal void <InitTransform>b__1(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

		internal void <InitTransform>b__2(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public MoveIndividualCommand <>4__this; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <UpdatePosition>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public MoveIndividualCommand <>4__this; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <OnUndo>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	internal enum Option : int
	{
		GizmoDefault = 0,
		IndividualNormal = 1,
		VertexNormal = 2,
		AverageNormal = 3,
	}

	[SerializeField]
	private Matrix4x4 worldToLocalMat; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private float <Distance>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <VertexIDs>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <LoopIDs>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceNormalUpdateIDs>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Vector3[] <OriginalPositions>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private Vector3[] <MoveNormalVector>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private Option <MoveOption>k__BackingField; //Field offset: 0xD0

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public float Distance
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] FaceNormalUpdateIDs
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

	public Vector3[] MoveNormalVector
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Option MoveOption
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Vector3[] OriginalPositions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] VertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public MoveIndividualCommand(UModelerXEditableMesh modeler, List<Int32> inVertexIDs, List<Int32> inFaceIDs, List<Vector3> inNormals, Option inMoveOption) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public float get_Distance() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_FaceNormalUpdateIDs() { }

	[CompilerGenerated]
	public Int32[] get_LoopIDs() { }

	[CompilerGenerated]
	public Vector3[] get_MoveNormalVector() { }

	[CompilerGenerated]
	public Option get_MoveOption() { }

	[CompilerGenerated]
	public Vector3[] get_OriginalPositions() { }

	[CompilerGenerated]
	public Int32[] get_VertexIDs() { }

	protected void InitTransform() { }

	internal override void InvalidateData() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_Distance(float value) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_FaceNormalUpdateIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_LoopIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_MoveNormalVector(Vector3[] value) { }

	[CompilerGenerated]
	public void set_MoveOption(Option value) { }

	[CompilerGenerated]
	public void set_OriginalPositions(Vector3[] value) { }

	[CompilerGenerated]
	public void set_VertexIDs(Int32[] value) { }

	protected void UpdateLoops() { }

	public void UpdatePosition(bool isRedoing) { }

}

