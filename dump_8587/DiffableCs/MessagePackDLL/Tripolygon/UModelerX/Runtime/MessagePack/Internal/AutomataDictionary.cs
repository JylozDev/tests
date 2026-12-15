namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

public class AutomataDictionary : IEnumerable<KeyValuePair`2<String, Int32>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <YieldCore>d__8 : IEnumerable<KeyValuePair`2<String, Int32>>, IEnumerable, IEnumerator<KeyValuePair`2<String, Int32>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<String, Int32> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		private IEnumerable<AutomataNode> nexts; //Field offset: 0x30
		public IEnumerable<AutomataNode> <>3__nexts; //Field offset: 0x38
		private IEnumerator<AutomataNode> <>7__wrap1; //Field offset: 0x40
		private AutomataNode <item>5__3; //Field offset: 0x48
		private IEnumerator<KeyValuePair`2<String, Int32>> <>7__wrap3; //Field offset: 0x50

		private override KeyValuePair<String, Int32> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Int32>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 69
		}

		[DebuggerHidden]
		public <YieldCore>d__8(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<KeyValuePair`2<String, Int32>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.Int32>>.GetEnumerator() { }

		[DebuggerHidden]
		private override KeyValuePair<String, Int32> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Int32>>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private class AutomataNode : IComparable<AutomataNode>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<AutomataNode, Boolean> <>9__18_0; //Field offset: 0x8
			public static Func<AutomataNode, Boolean> <>9__18_1; //Field offset: 0x10

			private static <>c() { }

			public <>c() { }

			internal bool <EmitSearchNextCore>b__18_0(AutomataNode x) { }

			internal bool <EmitSearchNextCore>b__18_1(AutomataNode x) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass18_0
		{
			public ILGenerator il; //Field offset: 0x10

			public <>c__DisplayClass18_0() { }

			internal Label <EmitSearchNextCore>b__2(int _) { }

			internal Label <EmitSearchNextCore>b__3(int _) { }

		}

		[CompilerGenerated]
		private sealed class <YieldChildren>d__16 : IEnumerable<AutomataNode>, IEnumerable, IEnumerator<AutomataNode>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private AutomataNode <>2__current; //Field offset: 0x18
			private int <>l__initialThreadId; //Field offset: 0x20
			public AutomataNode <>4__this; //Field offset: 0x28
			private int <i>5__2; //Field offset: 0x30

			private override AutomataNode System.Collections.Generic.IEnumerator<Tripolygon.UModelerX.Runtime.MessagePack.Internal.AutomataDictionary.AutomataNode>.Current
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
			public <YieldChildren>d__16(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override IEnumerator<AutomataNode> System.Collections.Generic.IEnumerable<Tripolygon.UModelerX.Runtime.MessagePack.Internal.AutomataDictionary.AutomataNode>.GetEnumerator() { }

			[DebuggerHidden]
			private override AutomataNode System.Collections.Generic.IEnumerator<Tripolygon.UModelerX.Runtime.MessagePack.Internal.AutomataDictionary.AutomataNode>.get_Current() { }

			[DebuggerHidden]
			private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		private static readonly AutomataNode[] emptyNodes; //Field offset: 0x0
		private static readonly UInt64[] emptyKeys; //Field offset: 0x8
		public ulong Key; //Field offset: 0x10
		public int Value; //Field offset: 0x18
		public string originalKey; //Field offset: 0x20
		private AutomataNode[] nexts; //Field offset: 0x28
		private UInt64[] nextKeys; //Field offset: 0x30
		private int count; //Field offset: 0x38

		public bool HasChildren
		{
			 get { } //Length: 8
		}

		private static AutomataNode() { }

		public AutomataNode(ulong key) { }

		public AutomataNode Add(ulong key) { }

		public AutomataNode Add(ulong key, int value, string originalKey) { }

		internal static int BinarySearch(UInt64[] array, int index, int length, ulong value) { }

		public override int CompareTo(AutomataNode other) { }

		public void EmitSearchNext(ILGenerator il, LocalBuilder p, LocalBuilder rest, LocalBuilder key, Action<KeyValuePair`2<String, Int32>> onFound, Action onNotFound) { }

		private static void EmitSearchNextCore(ILGenerator il, LocalBuilder p, LocalBuilder rest, LocalBuilder key, Action<KeyValuePair`2<String, Int32>> onFound, Action onNotFound, AutomataNode[] nexts, int count) { }

		public bool get_HasChildren() { }

		public AutomataNode SearchNextSafe(Byte[] p, ref int offset, ref int rest) { }

		[IteratorStateMachine(typeof(<YieldChildren>d__16))]
		public IEnumerable<AutomataNode> YieldChildren() { }

	}

	private readonly AutomataNode root; //Field offset: 0x10

	public AutomataDictionary() { }

	public void Add(string str, int value) { }

	public void EmitMatch(ILGenerator il, LocalBuilder p, LocalBuilder rest, LocalBuilder key, Action<KeyValuePair`2<String, Int32>> onFound, Action onNotFound) { }

	public override IEnumerator<KeyValuePair`2<String, Int32>> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public virtual string ToString() { }

	private static void ToStringCore(IEnumerable<AutomataNode> nexts, StringBuilder sb, int depth) { }

	public bool TryGetValueSafe(ArraySegment<Byte> key, out int value) { }

	[IteratorStateMachine(typeof(<YieldCore>d__8))]
	private static IEnumerable<KeyValuePair`2<String, Int32>> YieldCore(IEnumerable<AutomataNode> nexts) { }

}

