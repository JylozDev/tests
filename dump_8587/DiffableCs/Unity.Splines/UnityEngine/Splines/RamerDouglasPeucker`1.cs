namespace UnityEngine.Splines;

internal class RamerDouglasPeucker
{
	private struct Range
	{
		public int Start; //Field offset: 0x0
		public int Count; //Field offset: 0x0

		public int End
		{
			 get { } //Length: 8
		}

		public Range(int start, int count) { }

		public int get_End() { }

		public virtual string ToString() { }

	}

	private T m_Points; //Field offset: 0x0
	private Boolean[] m_Keep; //Field offset: 0x0
	private float m_Epsilon; //Field offset: 0x0
	private int m_KeepCount; //Field offset: 0x0

	public RamerDouglasPeucker`1(T points) { }

	private void Discard(Range<T> range) { }

	private ValueTuple<Int32, Single> FindFarthest(Range<T> range) { }

	private void Keep(int index) { }

	public void Reduce(List<float3> results, float epsilon) { }

	private void Reduce(Range<T> range) { }

}

