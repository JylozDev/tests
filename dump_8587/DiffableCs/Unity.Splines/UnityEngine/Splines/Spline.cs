namespace UnityEngine.Splines;

[DefaultMember("Item")]
public class Spline : ISpline, IReadOnlyList<BezierKnot>, IEnumerable<BezierKnot>, IEnumerable, IReadOnlyCollection<BezierKnot>, IList<BezierKnot>, ICollection<BezierKnot>
{
	[CompilerGenerated]
	private sealed class <get_embeddedSplineData>d__15 : IEnumerable<ISplineModificationHandler>, IEnumerable, IEnumerator<ISplineModificationHandler>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ISplineModificationHandler <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Spline <>4__this; //Field offset: 0x28
		private IEnumerator<SplineDataKeyValuePair`1<Int32>> <>7__wrap1; //Field offset: 0x30
		private IEnumerator<SplineDataKeyValuePair`1<Single>> <>7__wrap2; //Field offset: 0x38
		private IEnumerator<SplineDataKeyValuePair`1<float4>> <>7__wrap3; //Field offset: 0x40
		private IEnumerator<SplineDataKeyValuePair`1<Object>> <>7__wrap4; //Field offset: 0x48

		private override ISplineModificationHandler System.Collections.Generic.IEnumerator<UnityEngine.Splines.ISplineModificationHandler>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <get_embeddedSplineData>d__15(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private void <>m__Finally4() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ISplineModificationHandler> System.Collections.Generic.IEnumerable<UnityEngine.Splines.ISplineModificationHandler>.GetEnumerator() { }

		[DebuggerHidden]
		private override ISplineModificationHandler System.Collections.Generic.IEnumerator<UnityEngine.Splines.ISplineModificationHandler>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private sealed class MetaData
	{
		public TangentMode Mode; //Field offset: 0x10
		public float Tension; //Field offset: 0x14
		private DistanceToInterpolation[] m_DistanceToInterpolation; //Field offset: 0x18
		private float3[] m_UpVectors; //Field offset: 0x20

		public DistanceToInterpolation[] DistanceToInterpolation
		{
			 get { } //Length: 107
		}

		public float3[] UpVectors
		{
			 get { } //Length: 107
		}

		public MetaData() { }

		public MetaData(MetaData toCopy) { }

		public DistanceToInterpolation[] get_DistanceToInterpolation() { }

		public float3[] get_UpVectors() { }

		public void InvalidateCache() { }

	}

	private const TangentMode k_DefaultTangentMode = 4; //Field offset: 0x0
	private const BezierTangent k_DefaultMainTangent = 1; //Field offset: 0x0
	private const int k_BatchModification = -1; //Field offset: 0x0
	private const int k_CurveDistanceLutResolution = 30; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Spline, Int32, SplineModification> Changed; //Field offset: 0x0
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	private SplineType m_EditModeType; //Field offset: 0x10
	[SerializeField]
	private List<BezierKnot> m_Knots; //Field offset: 0x18
	private float m_Length; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private List<MetaData> m_MetaData; //Field offset: 0x28
	[SerializeField]
	private bool m_Closed; //Field offset: 0x30
	[SerializeField]
	private SplineDataDictionary<Int32> m_IntData; //Field offset: 0x38
	[SerializeField]
	private SplineDataDictionary<Single> m_FloatData; //Field offset: 0x40
	[SerializeField]
	private SplineDataDictionary<float4> m_Float4Data; //Field offset: 0x48
	[SerializeField]
	private SplineDataDictionary<Object> m_ObjectData; //Field offset: 0x50
	[CompilerGenerated]
	private Action changed; //Field offset: 0x58
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"curve0", "curve1"})]
	private ValueTuple<Single, Single> m_LastKnotChangeCurveLengths; //Field offset: 0x60

	[Obsolete("Deprecated, use Changed instead.")]
	public event Action changed
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public static event Action<Spline, Int32, SplineModification> Changed
	{
		[CompilerGenerated]
		 add { } //Length: 215
		[CompilerGenerated]
		 remove { } //Length: 215
	}

	public override bool Closed
	{
		 get { } //Length: 5
		 set { } //Length: 252
	}

	public override int Count
	{
		 get { } //Length: 60
	}

	[Obsolete("Use GetTangentMode and SetTangentMode.")]
	public SplineType EditType
	{
		 get { } //Length: 5
		 set { } //Length: 167
	}

	private IEnumerable<ISplineModificationHandler> embeddedSplineData
	{
		[IteratorStateMachine(typeof(<get_embeddedSplineData>d__15))]
		private get { } //Length: 113
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public override BezierKnot Item
	{
		 get { } //Length: 138
		 set { } //Length: 130
	}

	public IEnumerable<BezierKnot> Knots
	{
		 get { } //Length: 5
		 set { } //Length: 245
	}

	public Spline(IEnumerable<float3> knotPositions, TangentMode tangentMode = 0, bool closed = false) { }

	public Spline() { }

	public Spline(int knotCapacity, bool closed = false) { }

	public Spline(Spline spline) { }

	public Spline(IEnumerable<BezierKnot> knots, bool closed = false) { }

	public void Add(Spline spline) { }

	public void Add(BezierKnot item, TangentMode mode, float tension) { }

	public void Add(BezierKnot item, TangentMode mode) { }

	public void Add(float3 knotPosition, TangentMode tangentMode = 0) { }

	public override void Add(BezierKnot item) { }

	[CompilerGenerated]
	public void add_changed(Action value) { }

	[CompilerGenerated]
	public static void add_Changed(Action<Spline, Int32, SplineModification> value) { }

	public void AddRange(IEnumerable<float3> knotPositions, TangentMode tangentMode = 0) { }

	private void ApplyTangentModeNoNotify(int index, BezierTangent main = 1) { }

	internal void CacheKnotOperationCurves(int index) { }

	internal void CheckAutoSmoothExtremityKnots() { }

	public override void Clear() { }

	public override bool Contains(BezierKnot item) { }

	public void Copy(Spline copyFrom) { }

	public override void CopyTo(BezierKnot[] array, int arrayIndex) { }

	public void EnforceTangentModeNoNotify(SplineRange range) { }

	public void EnforceTangentModeNoNotify(int index) { }

	private void EnsureMetaDataValid() { }

	public override bool get_Closed() { }

	public override int get_Count() { }

	public SplineType get_EditType() { }

	[IteratorStateMachine(typeof(<get_embeddedSplineData>d__15))]
	private IEnumerable<ISplineModificationHandler> get_embeddedSplineData() { }

	public override bool get_IsReadOnly() { }

	public override BezierKnot get_Item(int index) { }

	public IEnumerable<BezierKnot> get_Knots() { }

	public float GetAutoSmoothTension(int index) { }

	public override BezierCurve GetCurve(int index) { }

	private DistanceToInterpolation[] GetCurveDistanceLut(int index) { }

	public override float GetCurveInterpolation(int curveIndex, float curveDistance) { }

	public override float GetCurveLength(int index) { }

	public override float3 GetCurveUpVector(int index, float t) { }

	public override IEnumerator<BezierKnot> GetEnumerator() { }

	public IEnumerable<String> GetFloat4DataKeys() { }

	public IEnumerable<SplineData`1<float4>> GetFloat4DataValues() { }

	public IEnumerable<String> GetFloatDataKeys() { }

	public IEnumerable<SplineData`1<Single>> GetFloatDataValues() { }

	public IEnumerable<String> GetIntDataKeys() { }

	public IEnumerable<SplineData`1<Int32>> GetIntDataValues() { }

	public override float GetLength() { }

	public IEnumerable<String> GetObjectDataKeys() { }

	public IEnumerable<SplineData`1<Object>> GetObjectDataValues() { }

	public SplineData<float4> GetOrCreateFloat4Data(string key) { }

	public SplineData<Single> GetOrCreateFloatData(string key) { }

	public SplineData<Int32> GetOrCreateIntData(string key) { }

	public SplineData<Object> GetOrCreateObjectData(string key) { }

	public IEnumerable<String> GetSplineDataKeys(EmbeddedSplineDataType type) { }

	public TangentMode GetTangentMode(int index) { }

	public override int IndexOf(BezierKnot item) { }

	public void Insert(int index, float3 knotPosition, TangentMode tangentMode = 0) { }

	public override void Insert(int index, BezierKnot knot) { }

	public void Insert(int index, BezierKnot knot, TangentMode mode) { }

	public void Insert(int index, BezierKnot knot, TangentMode mode, float tension) { }

	private void InsertNoNotify(int index, BezierKnot knot, TangentMode mode, float tension) { }

	internal void InsertOnCurve(int index, float curveT) { }

	public void InsertRange(int index, IEnumerable<float3> knotPositions, TangentMode tangentMode = 0) { }

	private void InsertRangeNoNotify(int index, IEnumerable<float3> knotPositions, TangentMode tangentMode = 0, bool cacheCurves = false) { }

	protected override void OnSplineChanged() { }

	public override bool Remove(BezierKnot item) { }

	[CompilerGenerated]
	public void remove_changed(Action value) { }

	[CompilerGenerated]
	public static void remove_Changed(Action<Spline, Int32, SplineModification> value) { }

	public override void RemoveAt(int index) { }

	public bool RemoveFloat4Data(string key) { }

	public bool RemoveFloatData(string key) { }

	public bool RemoveIntData(string key) { }

	public bool RemoveObjectData(string key) { }

	internal void RemoveUnusedSplineData() { }

	public void Resize(int newSize) { }

	public void set_Closed(bool value) { }

	public void set_EditType(SplineType value) { }

	public override void set_Item(int index, BezierKnot value) { }

	public void set_Knots(IEnumerable<BezierKnot> value) { }

	public void SetAutoSmoothTension(SplineRange range, float tension) { }

	public void SetAutoSmoothTension(int index, float tension) { }

	private void SetAutoSmoothTensionInternal(SplineRange range, float tension, bool setDirty) { }

	public void SetAutoSmoothTensionNoNotify(SplineRange range, float tension) { }

	public void SetAutoSmoothTensionNoNotify(int index, float tension) { }

	internal void SetDirty(SplineModification modificationEvent, int knotIndex = -1) { }

	internal void SetDirtyNoNotify() { }

	public void SetFloat4Data(string key, SplineData<float4> value) { }

	public void SetFloatData(string key, SplineData<Single> value) { }

	public void SetIntData(string key, SplineData<Int32> value) { }

	public void SetKnot(int index, BezierKnot value, BezierTangent main = 1) { }

	public void SetKnotNoNotify(int index, BezierKnot value, BezierTangent main = 1) { }

	public void SetObjectData(string key, SplineData<Object> value) { }

	public void SetTangentMode(SplineRange range, TangentMode mode, BezierTangent main = 1) { }

	public void SetTangentMode(int index, TangentMode mode, BezierTangent main = 1) { }

	public void SetTangentMode(TangentMode mode) { }

	public void SetTangentModeNoNotify(int index, TangentMode mode, BezierTangent main = 1) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public BezierKnot[] ToArray() { }

	public bool TryGetFloat4Data(string key, out SplineData<float4>& data) { }

	public bool TryGetFloatData(string key, out SplineData<Single>& data) { }

	public bool TryGetIntData(string key, out SplineData<Int32>& data) { }

	public bool TryGetObjectData(string key, out SplineData<Object>& data) { }

	public void Warmup() { }

	private void WarmUpCurveUps() { }

}

