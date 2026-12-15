namespace UI;

[RequireComponent(typeof(CanvasRenderer))]
public class UiGraphLineView : MaskableGraphic, ISerializationCallbackReceiver
{
	[Nullable(0)]
	[NullableContext(1)]
	internal class Point : IEquatable<Point>
	{
		[CompilerGenerated]
		private readonly long <X>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly long <Y>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public long X
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public long Y
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public Point(long X, long Y) { }

		[CompilerGenerated]
		protected Point(Point original) { }

		[CompilerGenerated]
		public override Point <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long X, out long Y) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Point other) { }

		[CompilerGenerated]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_X() { }

		[CompilerGenerated]
		public long get_Y() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Point left, Point right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Point left, Point right) { }

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Min(0)]
	[SerializeField]
	private float _thickness; //Field offset: 0xE0
	[Range(0, 1)]
	[SerializeField]
	private float _minAlpha; //Field offset: 0xE4
	[Range(0, 1)]
	[SerializeField]
	private float _maxAlpha; //Field offset: 0xE8
	private readonly List<Point> _points; //Field offset: 0xF0
	private readonly List<Vector2> _positions; //Field offset: 0xF8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Min", "Max"})]
	private ValueTuple<Int64, Int64> _rangeX; //Field offset: 0x100
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Min", "Max"})]
	private ValueTuple<Int64, Int64> _rangeY; //Field offset: 0x110
	private long _intervalX; //Field offset: 0x120
	private long _intervalY; //Field offset: 0x128
	private float _halfThickness; //Field offset: 0x130

	public UiGraphLineView() { }

	private static void AddQuads(VertexHelper vertexHelper, int firstVertex, int pointsCount) { }

	private Color GetGradientColor(float positionY) { }

	private static Vector2 GetNormal(Vector2 direction) { }

	private Vector2 GetOffset(int index) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	protected virtual void OnPopulateMesh(VertexHelper vertexHelper) { }

	public void SetHorizontalAxis(long min, long max, long interval) { }

	public void SetPoints(List<Point> points) { }

	public void SetVerticalAxis(long min, long max, long interval) { }

	public bool TryGetNearestPoint(Vector2 localPosition, out Vector2 pointPosition, out int index) { }

	private void UpdateGradient(VertexHelper vertexHelper) { }

	private void UpdateLine(VertexHelper vertexHelper) { }

	private void UpdatePositions() { }

}

