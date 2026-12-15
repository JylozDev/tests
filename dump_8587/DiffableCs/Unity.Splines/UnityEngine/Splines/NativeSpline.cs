namespace UnityEngine.Splines;

[DefaultMember("Item")]
public struct NativeSpline : ISpline, IReadOnlyList<BezierKnot>, IEnumerable<BezierKnot>, IEnumerable, IReadOnlyCollection<BezierKnot>, IDisposable
{
	[DefaultMember("Item")]
	private struct Slice : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
	{
		private NativeSlice<T> m_Slice; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 54
		}

		public override T Item
		{
			 get { } //Length: 67
		}

		public Slice`1(NativeArray<T> array, int start, int count) { }

		public override int get_Count() { }

		public override T get_Item(int index) { }

		public override IEnumerator<T> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private const int k_SegmentResolution = 30; //Field offset: 0x0
	[ReadOnly]
	private NativeArray<BezierKnot> m_Knots; //Field offset: 0x0
	[ReadOnly]
	private NativeArray<BezierCurve> m_Curves; //Field offset: 0x10
	[ReadOnly]
	private NativeArray<DistanceToInterpolation> m_SegmentLengthsLookupTable; //Field offset: 0x20
	[ReadOnly]
	private NativeArray<float3> m_UpVectorsLookupTable; //Field offset: 0x30
	private bool m_Closed; //Field offset: 0x40
	private float m_Length; //Field offset: 0x44

	public override bool Closed
	{
		 get { } //Length: 5
	}

	public override int Count
	{
		 get { } //Length: 4
	}

	public NativeArray<BezierCurve> Curves
	{
		 get { } //Length: 11
	}

	public override BezierKnot Item
	{
		 get { } //Length: 50
	}

	public NativeArray<BezierKnot> Knots
	{
		 get { } //Length: 10
	}

	public NativeSpline(ISpline spline, float4x4 transform, Allocator allocator = 2) { }

	public NativeSpline(IReadOnlyList<BezierKnot> knots, IReadOnlyList<Int32> splits, bool closed, float4x4 transform, bool cacheUpVectors, Allocator allocator = 2) { }

	public NativeSpline(IReadOnlyList<BezierKnot> knots, IReadOnlyList<Int32> splits, bool closed, float4x4 transform, Allocator allocator = 2) { }

	public NativeSpline(IReadOnlyList<BezierKnot> knots, bool closed, float4x4 transform, bool cacheUpVectors, Allocator allocator = 2) { }

	public NativeSpline(ISpline spline, Allocator allocator = 2) { }

	public NativeSpline(ISpline spline, bool cacheUpVectors, Allocator allocator = 2) { }

	public NativeSpline(ISpline spline, float4x4 transform, bool cacheUpVectors, Allocator allocator = 2) { }

	public NativeSpline(IReadOnlyList<BezierKnot> knots, bool closed, float4x4 transform, Allocator allocator = 2) { }

	public override void Dispose() { }

	public override bool get_Closed() { }

	public override int get_Count() { }

	public NativeArray<BezierCurve> get_Curves() { }

	public override BezierKnot get_Item(int index) { }

	public NativeArray<BezierKnot> get_Knots() { }

	public override BezierCurve GetCurve(int index) { }

	public override float GetCurveInterpolation(int curveIndex, float curveDistance) { }

	public override float GetCurveLength(int curveIndex) { }

	public override float3 GetCurveUpVector(int index, float t) { }

	public override IEnumerator<BezierKnot> GetEnumerator() { }

	public override float GetLength() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

