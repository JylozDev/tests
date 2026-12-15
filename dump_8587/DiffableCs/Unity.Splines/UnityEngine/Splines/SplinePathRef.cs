namespace UnityEngine.Splines;

internal class SplinePathRef
{
	internal class SliceRef
	{
		[SerializeField]
		public int Index; //Field offset: 0x10
		[SerializeField]
		public SplineRange Range; //Field offset: 0x14

		public SliceRef(int splineIndex, SplineRange range) { }

	}

	[SerializeField]
	public SliceRef[] Splines; //Field offset: 0x10

	public SplinePathRef() { }

	public SplinePathRef(IEnumerable<SliceRef> slices) { }

}

