namespace UnityEngine.Splines;

[DefaultMember("Item")]
public struct SplineRange : IEnumerable<Int32>, IEnumerable
{
	internal struct SplineRangeEnumerator : IEnumerator<Int32>, IEnumerator, IDisposable
	{
		private int m_Index; //Field offset: 0x0
		private int m_Start; //Field offset: 0x4
		private int m_End; //Field offset: 0x8
		private int m_Count; //Field offset: 0xC
		private bool m_Reverse; //Field offset: 0x10

		public override int Current
		{
			 get { } //Length: 18
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 48
		}

		public SplineRangeEnumerator(SplineRange range) { }

		public override void Dispose() { }

		public override int get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[SerializeField]
	private int m_Start; //Field offset: 0x0
	[SerializeField]
	private int m_Count; //Field offset: 0x4
	[SerializeField]
	private SliceDirection m_Direction; //Field offset: 0x8

	public int Count
	{
		 get { } //Length: 4
		 set { } //Length: 13
	}

	public SliceDirection Direction
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int End
	{
		 get { } //Length: 27
	}

	public int Item
	{
		 get { } //Length: 19
	}

	public int Start
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public SplineRange(int start, int count) { }

	public SplineRange(int start, int count, SliceDirection direction) { }

	public int get_Count() { }

	public SliceDirection get_Direction() { }

	public int get_End() { }

	public int get_Item(int index) { }

	public int get_Start() { }

	public override IEnumerator<Int32> GetEnumerator() { }

	public void set_Count(int value) { }

	public void set_Direction(SliceDirection value) { }

	public void set_Start(int value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public virtual string ToString() { }

}

