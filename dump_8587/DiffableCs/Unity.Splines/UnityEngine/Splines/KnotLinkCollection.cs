namespace UnityEngine.Splines;

public sealed class KnotLinkCollection
{
	[DefaultMember("Item")]
	private sealed class KnotLink : IReadOnlyList<SplineKnotIndex>, IEnumerable<SplineKnotIndex>, IEnumerable, IReadOnlyCollection<SplineKnotIndex>
	{
		public SplineKnotIndex[] Knots; //Field offset: 0x10

		public override int Count
		{
			 get { } //Length: 26
		}

		public override SplineKnotIndex Item
		{
			 get { } //Length: 43
		}

		public KnotLink() { }

		public override int get_Count() { }

		public override SplineKnotIndex get_Item(int index) { }

		public override IEnumerator<SplineKnotIndex> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[SerializeField]
	private KnotLink[] m_KnotsLink; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 26
	}

	public KnotLinkCollection() { }

	public void Clear() { }

	public int get_Count() { }

	public IReadOnlyList<SplineKnotIndex> GetKnotLinks(SplineKnotIndex knotIndex) { }

	private KnotLink GetKnotLinksInternal(SplineKnotIndex index) { }

	public void KnotIndexChanged(int splineIndex, int previousKnotIndex, int newKnotIndex) { }

	public void KnotIndexChanged(SplineKnotIndex previousIndex, SplineKnotIndex newIndex) { }

	public void KnotInserted(int splineIndex, int knotIndex) { }

	public void KnotInserted(SplineKnotIndex index) { }

	public void KnotRemoved(int splineIndex, int knotIndex) { }

	public void KnotRemoved(SplineKnotIndex index) { }

	public void Link(SplineKnotIndex knotA, SplineKnotIndex knotB) { }

	public void ShiftKnotIndices(SplineKnotIndex index, int offset) { }

	public void SplineIndexChanged(int previousIndex, int newIndex) { }

	public void SplineRemoved(int splineIndex) { }

	public bool TryGetKnotLinks(SplineKnotIndex knotIndex, out IReadOnlyList<SplineKnotIndex>& linkedKnots) { }

	public void Unlink(SplineKnotIndex knot) { }

}

