namespace UnityEngine.Splines;

[DefaultMember("Item")]
public class SplineData : IEnumerable<DataPoint`1<T>>, IEnumerable, ISplineModificationHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<DataPoint`1<T>, Single> <>9__17_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal float <get_Indexes>b__17_0(DataPoint<T> dp) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public float t; //Field offset: 0x0

		public <>c__DisplayClass32_0() { }

		internal bool <RemoveDataPoint>b__0(DataPoint<T> point) { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__46 : IEnumerator<DataPoint`1<T>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private DataPoint<T> <>2__current; //Field offset: 0x0
		public SplineData<T> <>4__this; //Field offset: 0x0
		private int <i>5__2; //Field offset: 0x0
		private int <c>5__3; //Field offset: 0x0

		private override DataPoint<T> System.Collections.Generic.IEnumerator<UnityEngine.Splines.DataPoint<T>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 43
		}

		[DebuggerHidden]
		public <GetEnumerator>d__46(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override DataPoint<T> System.Collections.Generic.IEnumerator<UnityEngine.Splines.DataPoint<T>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static readonly DataPointComparer<DataPoint`1<T>> k_DataPointComparer; //Field offset: 0x0
	[SerializeField]
	private PathIndexUnit m_IndexUnit; //Field offset: 0x0
	[SerializeField]
	private T m_DefaultValue; //Field offset: 0x0
	[SerializeField]
	private List<DataPoint`1<T>> m_DataPoints; //Field offset: 0x0
	private bool m_NeedsSort; //Field offset: 0x0
	[CompilerGenerated]
	private Action changed; //Field offset: 0x0
	[CompilerGenerated]
	private Action Changed; //Field offset: 0x0

	[Obsolete("Use Changed instead.", False)]
	public event Action changed
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action Changed
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public int Count
	{
		 get { } //Length: 26
	}

	public T DefaultValue
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public IEnumerable<Single> Indexes
	{
		 get { } //Length: 432
	}

	public DataPoint<T> Item
	{
		 get { } //Length: 42
		 set { } //Length: 242
	}

	public PathIndexUnit PathIndexUnit
	{
		 get { } //Length: 95
		 set { } //Length: 4
	}

	private static SplineData`1() { }

	public SplineData`1(IEnumerable<DataPoint`1<T>> dataPoints) { }

	public SplineData`1(T init) { }

	public SplineData`1() { }

	public void Add(float t, T data) { }

	public int Add(DataPoint<T> dataPoint) { }

	[CompilerGenerated]
	public void add_changed(Action value) { }

	[CompilerGenerated]
	public void add_Changed(Action value) { }

	public int AddDataPointWithDefaultValue(float t, bool useDefaultValue = false) { }

	private static float ClampInt(float index, int lowerBound, int upperBound) { }

	public void Clear() { }

	public void ConvertPathUnit(TSplineType spline, PathIndexUnit toUnit) { }

	public T Evaluate(TSpline spline, float t, PathIndexUnit indexUnit, TInterpolator interpolator) { }

	public T Evaluate(TSpline spline, float t, TInterpolator interpolator) { }

	internal void ForceSort() { }

	public int get_Count() { }

	public T get_DefaultValue() { }

	public IEnumerable<Single> get_Indexes() { }

	public DataPoint<T> get_Item(int index) { }

	public PathIndexUnit get_PathIndexUnit() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__46))]
	public override IEnumerator<DataPoint`1<T>> GetEnumerator() { }

	private ValueTuple<Int32, Int32, Single> GetIndex(float t, float splineLength, int knotCount, bool closed) { }

	public float GetNormalizedInterpolation(TSplineType spline, float t) { }

	public int MoveDataPoint(int index, float newIndex) { }

	[CompilerGenerated]
	public void remove_changed(Action value) { }

	[CompilerGenerated]
	public void remove_Changed(Action value) { }

	public void RemoveAt(int index) { }

	public bool RemoveDataPoint(float t) { }

	private int ResolveBinaryIndex(int index, bool wrap) { }

	public void set_DefaultValue(T value) { }

	public void set_Item(int index, DataPoint<T> value) { }

	public void set_PathIndexUnit(PathIndexUnit value) { }

	public void SetDataPoint(int index, DataPoint<T> value) { }

	public void SetDataPointNoSort(int index, DataPoint<T> value) { }

	private void SetDirty() { }

	public void SortIfNecessary() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override void UnityEngine.Splines.ISplineModificationHandler.OnSplineModified(SplineModificationData data) { }

	private static int Wrap(int value, int lowerBound, int upperBound) { }

	private static float WrapInt(float index, int lowerBound, int upperBound) { }

}

