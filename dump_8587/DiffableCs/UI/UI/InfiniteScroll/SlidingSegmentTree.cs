namespace UI.InfiniteScroll;

public class SlidingSegmentTree
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public Func<Int32, Single> getValue; //Field offset: 0x10
		public SlidingSegmentTree <>4__this; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal float <.ctor>b__0(int x) { }

	}

	private class SegmentTree
	{
		private readonly Single[] _tree; //Field offset: 0x10
		private readonly int _capacity; //Field offset: 0x18
		private readonly Func<Int32, Single> _getValue; //Field offset: 0x20

		public SegmentTree(int capacity, Func<Int32, Single> getValue) { }

		public void Build() { }

		private void Build(int node, int start, int end, int depth) { }

		public int FindMinIndexForSum(float x) { }

		private int FindMinIndexForSum(int node, int start, int end, float x) { }

		public float Query(int from, int to) { }

		private float Query(int node, int start, int end, int from, int to) { }

		public void UpdateValue(int index) { }

		private void UpdateValue(int node, int start, int end, int index, float newValue) { }

	}

	private readonly int _capacity; //Field offset: 0x10
	private readonly SegmentTree _tree; //Field offset: 0x18
	private int _slidingPivot; //Field offset: 0x20

	public SlidingSegmentTree(int capacity, Func<Int32, Single> getValue) { }

	public void Build() { }

	public float GetTotalValue() { }

	private int Index(int innerIndex) { }

	private int InnerIndex(int index) { }

	public int QueryIndex(float sum) { }

	public float QuerySum(int from, int to) { }

	public void SlideForward() { }

	public void UpdateValueAtIndex(int index) { }

}

