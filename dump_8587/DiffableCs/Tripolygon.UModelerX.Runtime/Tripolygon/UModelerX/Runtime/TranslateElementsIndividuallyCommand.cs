namespace Tripolygon.UModelerX.Runtime;

public class TranslateElementsIndividuallyCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"uvID", "uvChannel", "faceBarycentric"})]
		public static Func<ValueTuple`3<Int32, Int32, BarycentricCoords>, Int32> <>9__4_1; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"uvID", "uvChannel", "faceBarycentric"})]
		public static Func<IGrouping`2<Int32, ValueTuple`3<Int32, Int32, BarycentricCoords>>, Int32> <>9__4_2; //Field offset: 0x10
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"uvID", "uvChannel", "faceBarycentric"})]
		public static Func<ValueTuple`3<Int32, Int32, BarycentricCoords>, BarycentricCoords> <>9__4_4; //Field offset: 0x18
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"uvID", "uvChannel", "faceBarycentric", "uvChannel", null})]
		public static Func<IGrouping`2<Int32, ValueTuple`3<Int32, Int32, BarycentricCoords>>, ValueTuple`2<Int32, List`1<BarycentricCoords>>> <>9__4_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal int <InitTransform>b__4_1(ValueTuple<Int32, Int32, BarycentricCoords> t) { }

		internal int <InitTransform>b__4_2(IGrouping<Int32, ValueTuple`3<Int32, Int32, BarycentricCoords>> mainGroup) { }

		internal ValueTuple<Int32, List`1<BarycentricCoords>> <InitTransform>b__4_3(IGrouping<Int32, ValueTuple`3<Int32, Int32, BarycentricCoords>> mainGroup) { }

		internal BarycentricCoords <InitTransform>b__4_4(ValueTuple<Int32, Int32, BarycentricCoords> a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public TranslateElementsIndividuallyCommand <>4__this; //Field offset: 0x10
		public Vector3[] deltas; //Field offset: 0x18
		public float rotationAngle; //Field offset: 0x20
		public Vector3 rotationAxis; //Field offset: 0x24
		public EdMesh edMesh; //Field offset: 0x30
		public Vector3[] softdeltas; //Field offset: 0x38

		public <>c__DisplayClass2_0() { }

		internal void <UpdatePositions>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

		internal void <UpdatePositions>b__1(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public TranslateElementsIndividuallyCommand <>4__this; //Field offset: 0x18
		public object lockFaceList; //Field offset: 0x20
		public List<Int32> facesList; //Field offset: 0x28

		public <>c__DisplayClass4_0() { }

		internal void <InitTransform>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass83_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public TranslateElementsIndividuallyCommand <>4__this; //Field offset: 0x18

		public <>c__DisplayClass83_0() { }

		internal void <OnUndo>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[SerializeField]
	private Matrix4x4 worldToLocalMat; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private EdMesh <EdMesh>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Vector3[] <Positions>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private Quaternion <Rotation>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <Scale>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <PivotPos>k__BackingField; //Field offset: 0xC4
	[CompilerGenerated]
	[SerializeField]
	private Quaternion <PivotRotation>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <VertexIDs>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <LoopIDs>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <TestLoopIDs>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private Vector3[] <OriginalPositions>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <SoftVertexIDs>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private Single[] <SoftVertexWeights>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private Vector3[] <SoftOriginalPositions>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <UpdateTriangulateFaceIDs>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private bool <PreserveUV>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <UVIDs>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[SerializeField]
	private Vector2[] <OriginalUVs>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[SerializeField]
	private Vector2[] <TransUVs>k__BackingField; //Field offset: 0x140
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"uvChannel", "barycentricCoords"})]
	private Dictionary<Int32, ValueTuple`2<Int32, List`1<BarycentricCoords>>> UVFaceDictionary; //Field offset: 0x148

	public EdMesh EdMesh
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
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

	public Vector2[] OriginalUVs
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

	private Vector3[] Positions
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool PreserveUV
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private Quaternion Rotation
	{
		[CompilerGenerated]
		private get { } //Length: 14
		[CompilerGenerated]
		private set { } //Length: 11
	}

	private Vector3 Scale
	{
		[CompilerGenerated]
		private get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public Vector3[] SoftOriginalPositions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] SoftVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Single[] SoftVertexWeights
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] TestLoopIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Vector2[] TransUVs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] UpdateTriangulateFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] UVIDs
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

	public TranslateElementsIndividuallyCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<Int32> inVertexIDs, Dictionary<Int32, Single> inSoftVertices, Vector3 inPivotPos, Quaternion inPivotRotation, bool preserveUV) { }

	public TranslateElementsIndividuallyCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<Int32> inVertexIDs, Dictionary<Int32, Single> inSoftVertices, Vector3 inPivotPos, bool preserveUV) { }

	[CompilerGenerated]
	public EdMesh get_EdMesh() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_LoopIDs() { }

	[CompilerGenerated]
	public Vector3[] get_OriginalPositions() { }

	[CompilerGenerated]
	public Vector2[] get_OriginalUVs() { }

	[CompilerGenerated]
	public Vector3 get_PivotPos() { }

	[CompilerGenerated]
	public Quaternion get_PivotRotation() { }

	[CompilerGenerated]
	private Vector3[] get_Positions() { }

	[CompilerGenerated]
	public bool get_PreserveUV() { }

	[CompilerGenerated]
	private Quaternion get_Rotation() { }

	[CompilerGenerated]
	private Vector3 get_Scale() { }

	[CompilerGenerated]
	public Vector3[] get_SoftOriginalPositions() { }

	[CompilerGenerated]
	public Int32[] get_SoftVertexIDs() { }

	[CompilerGenerated]
	public Single[] get_SoftVertexWeights() { }

	[CompilerGenerated]
	public Int32[] get_TestLoopIDs() { }

	[CompilerGenerated]
	public Vector2[] get_TransUVs() { }

	[CompilerGenerated]
	public Int32[] get_UpdateTriangulateFaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_UVIDs() { }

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
	public void set_OriginalUVs(Vector2[] value) { }

	[CompilerGenerated]
	public void set_PivotPos(Vector3 value) { }

	[CompilerGenerated]
	public void set_PivotRotation(Quaternion value) { }

	[CompilerGenerated]
	private void set_Positions(Vector3[] value) { }

	[CompilerGenerated]
	public void set_PreserveUV(bool value) { }

	[CompilerGenerated]
	private void set_Rotation(Quaternion value) { }

	[CompilerGenerated]
	private void set_Scale(Vector3 value) { }

	[CompilerGenerated]
	public void set_SoftOriginalPositions(Vector3[] value) { }

	[CompilerGenerated]
	public void set_SoftVertexIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_SoftVertexWeights(Single[] value) { }

	[CompilerGenerated]
	public void set_TestLoopIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_TransUVs(Vector2[] value) { }

	[CompilerGenerated]
	public void set_UpdateTriangulateFaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_UVIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_VertexIDs(Int32[] value) { }

	protected void UpdateLoops(bool updateRotation) { }

	public bool UpdatePositions(Vector3[] deltas, Vector3[] softdeltas, bool isRedo = false) { }

}

