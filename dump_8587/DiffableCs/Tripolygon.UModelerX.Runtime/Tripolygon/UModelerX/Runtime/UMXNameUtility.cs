namespace Tripolygon.UModelerX.Runtime;

public class UMXNameUtility
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, String> <>9__3_0; //Field offset: 0x8
		public static Func<Transform, String> <>9__4_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <GenerateNewName>b__3_0(string item) { }

		internal string <GenerateNewName>b__4_0(Transform item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__1
	{
		public static readonly <>c__1<T> <>9; //Field offset: 0x0
		public static Func<<>f__AnonymousType1`2<T, String>, T> <>9__1_2; //Field offset: 0x0

		private static <>c__1`1() { }

		public <>c__1`1() { }

		internal T <GenerateNewName>b__1_2(<>f__AnonymousType1<T, String> <>h__TransparentIdentifier0) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public Func<T, String> selector; //Field offset: 0x0
		public string pattern; //Field offset: 0x0

		public <>c__DisplayClass1_0`1() { }

		internal <>f__AnonymousType1<T, String> <GenerateNewName>b__0(T item) { }

		internal bool <GenerateNewName>b__1(<>f__AnonymousType1<T, String> <>h__TransparentIdentifier0) { }

	}

	[CompilerGenerated]
	private sealed class <GetChildren>d__5 : IEnumerable<Transform>, IEnumerable, IEnumerator<Transform>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Transform <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private Transform transform; //Field offset: 0x28
		public Transform <>3__transform; //Field offset: 0x30
		private GameObject[] <>7__wrap1; //Field offset: 0x38
		private int <>7__wrap2; //Field offset: 0x40

		private override Transform System.Collections.Generic.IEnumerator<UnityEngine.Transform>.Current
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
		public <GetChildren>d__5(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Transform> System.Collections.Generic.IEnumerable<UnityEngine.Transform>.GetEnumerator() { }

		[DebuggerHidden]
		private override Transform System.Collections.Generic.IEnumerator<UnityEngine.Transform>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public const string DefaultName = "UModelerX Object"; //Field offset: 0x0

	public UMXNameUtility() { }

	public static string GenerateNewName(IEnumerable<T> items, Func<T, String> selector, string defaultName) { }

	public static string GenerateNewName(IEnumerable<String> names, string defaultName) { }

	public static string GenerateNewName(Transform parentTransform = null, string name = "UModelerX Object") { }

	[IteratorStateMachine(typeof(<GetChildren>d__5))]
	private static IEnumerable<Transform> GetChildren(Transform transform) { }

	public static bool IsAlreadyNamedObject(string name, string newName = "UModelerX Object") { }

}

