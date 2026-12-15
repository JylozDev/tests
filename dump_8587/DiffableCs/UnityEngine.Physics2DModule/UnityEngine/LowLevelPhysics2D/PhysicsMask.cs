namespace UnityEngine.LowLevelPhysics2D;

public struct PhysicsMask : IEnumerable<Int32>, IEnumerable
{
	internal struct SetBitIterator : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
	{
		private int m_NextBitIndex; //Field offset: 0x0
		private ulong bitMask; //Field offset: 0x8

		private override int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[IsReadOnly]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[IsReadOnly]
			private get { } //Length: 34
		}

		public SetBitIterator(PhysicsMask bitMask) { }

		public override IEnumerator<Int32> GetEnumerator() { }

		[IsReadOnly]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[IsReadOnly]
		private override object System.Collections.IEnumerator.get_Current() { }

		private override bool System.Collections.IEnumerator.MoveNext() { }

		private override void System.Collections.IEnumerator.Reset() { }

		[IsReadOnly]
		private override void System.IDisposable.Dispose() { }

	}

	public static readonly PhysicsMask None; //Field offset: 0x0
	public static readonly PhysicsMask One; //Field offset: 0x8
	public static readonly PhysicsMask All; //Field offset: 0x10
	public ulong bitMask; //Field offset: 0x0

	private static PhysicsMask() { }

	[IsReadOnly]
	public override IEnumerator<Int32> GetEnumerator() { }

	public static PhysicsMask op_BitwiseOr(PhysicsMask bitMaskA, PhysicsMask bitMaskB) { }

	public static PhysicsMask op_Implicit(ulong value) { }

	public static ulong op_Implicit(PhysicsMask bitMask) { }

	[IsReadOnly]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[IsReadOnly]
	public virtual string ToString() { }

}

