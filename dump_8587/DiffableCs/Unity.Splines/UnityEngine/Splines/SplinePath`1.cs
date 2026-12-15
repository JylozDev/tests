namespace UnityEngine.Splines;

[DefaultMember("Item")]
public class SplinePath : ISpline, IReadOnlyList<BezierKnot>, IEnumerable<BezierKnot>, IEnumerable, IReadOnlyCollection<BezierKnot>, IHasEmptyCurves
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__7 : IEnumerator<BezierKnot>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private BezierKnot <>2__current; //Field offset: 0x0
		public SplinePath<T> <>4__this; //Field offset: 0x0
		private T[] <>7__wrap1; //Field offset: 0x0
		private int <>7__wrap2; //Field offset: 0x0
		private IEnumerator<BezierKnot> <>7__wrap3; //Field offset: 0x0

		private override BezierKnot System.Collections.Generic.IEnumerator<UnityEngine.Splines.BezierKnot>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 33
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 94
		}

		[DebuggerHidden]
		public <GetEnumerator>d__7(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override BezierKnot System.Collections.Generic.IEnumerator<UnityEngine.Splines.BezierKnot>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private T[] m_Splines; //Field offset: 0x0
	private Int32[] m_Splits; //Field offset: 0x0

	public override bool Closed
	{
		 get { } //Length: 3
	}

	public override int Count
	{
		 get { } //Length: 361
	}

	public override IReadOnlyList<Int32> EmptyCurves
	{
		 get { } //Length: 5
	}

	public override BezierKnot Item
	{
		 get { } //Length: 131
	}

	public BezierKnot Item
	{
		 get { } //Length: 251
	}

	public IReadOnlyList<T> Slices
	{
		 get { } //Length: 5
		 set { } //Length: 91
	}

	public SplinePath`1(IEnumerable<T> slices) { }

	private void BuildSplitData() { }

	public override bool get_Closed() { }

	public override int get_Count() { }

	public override IReadOnlyList<Int32> get_EmptyCurves() { }

	public BezierKnot get_Item(SplineKnotIndex index) { }

	public override BezierKnot get_Item(int index) { }

	public IReadOnlyList<T> get_Slices() { }

	internal SplineKnotIndex GetBranchKnotIndex(int knot) { }

	public override BezierCurve GetCurve(int knot) { }

	public override float GetCurveInterpolation(int curveIndex, float curveDistance) { }

	public override float GetCurveLength(int index) { }

	public override float3 GetCurveUpVector(int index, float t) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__7))]
	public override IEnumerator<BezierKnot> GetEnumerator() { }

	public override float GetLength() { }

	private bool IsDegenerate(int index) { }

	public void set_Slices(IReadOnlyList<T> value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

