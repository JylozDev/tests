namespace UnityEngine.Splines;

[DefaultMember("Item")]
public struct SplineSlice : ISpline, IReadOnlyList<BezierKnot>, IEnumerable<BezierKnot>, IEnumerable, IReadOnlyCollection<BezierKnot>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__10 : IEnumerator<BezierKnot>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private BezierKnot <>2__current; //Field offset: 0x0
		public SplineSlice<T> <>4__this; //Field offset: 0x0
		private int <i>5__2; //Field offset: 0x0
		private int <c>5__3; //Field offset: 0x0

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
		public <GetEnumerator>d__10(int <>1__state) { }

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

	public T Spline; //Field offset: 0x0
	public SplineRange Range; //Field offset: 0x0
	public float4x4 Transform; //Field offset: 0x0

	public override bool Closed
	{
		 get { } //Length: 3
	}

	public override int Count
	{
		 get { } //Length: 208
	}

	public override BezierKnot Item
	{
		 get { } //Length: 748
	}

	public SplineSlice`1(T spline, SplineRange range) { }

	public SplineSlice`1(T spline, SplineRange range, float4x4 transform) { }

	private static BezierKnot FlipTangents(BezierKnot knot) { }

	public override bool get_Closed() { }

	public override int get_Count() { }

	public override BezierKnot get_Item(int index) { }

	public override BezierCurve GetCurve(int index) { }

	public override float GetCurveInterpolation(int curveIndex, float curveDistance) { }

	public override float GetCurveLength(int index) { }

	public override float3 GetCurveUpVector(int index, float t) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__10))]
	public override IEnumerator<BezierKnot> GetEnumerator() { }

	public override float GetLength() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

