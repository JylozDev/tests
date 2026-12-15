namespace Tripolygon.UModelerX.Runtime;

public class RotationCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public RotationCommand <>4__this; //Field offset: 0x18
		public Matrix4x4 tm; //Field offset: 0x20

		public <>c__DisplayClass47_0() { }

		internal void <UpdateFromToRotation>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public RotationCommand <>4__this; //Field offset: 0x18

		public <>c__DisplayClass48_0() { }

		internal void <OnUndo>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		public RotationCommand <>4__this; //Field offset: 0x10
		public EdMesh edMesh; //Field offset: 0x18
		public Matrix4x4 tm; //Field offset: 0x20

		public <>c__DisplayClass49_0() { }

		internal void <OnExecute>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public RotationCommand <>4__this; //Field offset: 0x18
		public object lockFaceList; //Field offset: 0x20
		public List<Int32> facesList; //Field offset: 0x28

		public <>c__DisplayClass52_0() { }

		internal void <InitTransform>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private EdMesh <EdMesh>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <Position>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Quaternion <Rotation>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <Scale>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <PivotPos>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Quaternion <PivotRotation>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <VertexIDs>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <LoopIDs>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Vector3[] <OriginalPositions>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <UpdateTriangulateFaceIDs>k__BackingField; //Field offset: 0xC8
	[SerializeField]
	private Matrix4x4 worldToLocalMat; //Field offset: 0xD0

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public EdMesh EdMesh
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Int32[] FaceIDs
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

	public Vector3[] OriginalPositions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Vector3 PivotPos
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public Quaternion PivotRotation
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	private Vector3 Position
	{
		[CompilerGenerated]
		private get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public Quaternion Rotation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private Vector3 Scale
	{
		[CompilerGenerated]
		private get { } //Length: 22
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public Int32[] UpdateTriangulateFaceIDs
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

	public RotationCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<Int32> inVertexIDs, Vector3 inPivotPos, Quaternion inPivotRotation) { }

	public RotationCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<Int32> inVertexIDs, Vector3 inPivotPos) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public EdMesh get_EdMesh() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_LoopIDs() { }

	[CompilerGenerated]
	public Vector3[] get_OriginalPositions() { }

	[CompilerGenerated]
	public Vector3 get_PivotPos() { }

	[CompilerGenerated]
	public Quaternion get_PivotRotation() { }

	[CompilerGenerated]
	private Vector3 get_Position() { }

	[CompilerGenerated]
	public Quaternion get_Rotation() { }

	[CompilerGenerated]
	private Vector3 get_Scale() { }

	[CompilerGenerated]
	public Int32[] get_UpdateTriangulateFaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_VertexIDs() { }

	protected virtual EdMesh GetEdMesh() { }

	protected void InitTransform(Vector3 inPivotPos, Quaternion inPivotRotation) { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	protected void set_EdMesh(EdMesh value) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_LoopIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_OriginalPositions(Vector3[] value) { }

	[CompilerGenerated]
	public void set_PivotPos(Vector3 value) { }

	[CompilerGenerated]
	public void set_PivotRotation(Quaternion value) { }

	[CompilerGenerated]
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	public void set_Rotation(Quaternion value) { }

	[CompilerGenerated]
	private void set_Scale(Vector3 value) { }

	[CompilerGenerated]
	public void set_UpdateTriangulateFaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_VertexIDs(Int32[] value) { }

	public bool UpdateFromToRotation(Vector3 fromDireciton, Vector3 toDirection, bool isRedo = false) { }

	protected void UpdateLoops() { }

}

