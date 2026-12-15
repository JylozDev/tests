namespace Tripolygon.UModeler.Models;

[DefaultMember("Item")]
internal abstract class DependencyAttributeCollectionBase : IEnumerable<ValueTuple`2<A, M>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<A, M> <>9; //Field offset: 0x0
		public static Func<ValueTuple`2<A, M>, Int32> <>9__5_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.ctor>b__5_0(ValueTuple<A, M> item) { }

	}

	[CompilerGenerated]
	private sealed class <System-Collections-Generic-IEnumerable<System-ValueTuple<A,M>>-GetEnumerator>d__32 : IEnumerator<ValueTuple`2<A, M>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private ValueTuple<A, M> <>2__current; //Field offset: 0x0
		public DependencyAttributeCollectionBase<A, M> <>4__this; //Field offset: 0x0
		private ValueTuple<A, M>[] <>7__wrap1; //Field offset: 0x0
		private int <>7__wrap2; //Field offset: 0x0

		private override ValueTuple<A, M> System.Collections.Generic.IEnumerator<System.ValueTuple<A,M>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 43
		}

		[DebuggerHidden]
		public <System-Collections-Generic-IEnumerable<System-ValueTuple<A,M>>-GetEnumerator>d__32(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override ValueTuple<A, M> System.Collections.Generic.IEnumerator<System.ValueTuple<A,M>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <System-Collections-IEnumerable-GetEnumerator>d__33 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public DependencyAttributeCollectionBase<A, M> <>4__this; //Field offset: 0x0
		private ValueTuple<A, M>[] <>7__wrap1; //Field offset: 0x0
		private int <>7__wrap2; //Field offset: 0x0

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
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
		public <System-Collections-IEnumerable-GetEnumerator>d__33(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	protected static readonly AttributeTargets attributeTargets; //Field offset: 0x0
	private static readonly A[] emptyAttributes; //Field offset: 0x0
	private readonly ValueTuple<A, M>[] items; //Field offset: 0x0
	private readonly Dictionary<M, A[]> attributesByMemberInfo; //Field offset: 0x0
	[CompilerGenerated]
	private readonly DependencyAttributeCollectionBase<A, M> <Parent>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <Capacity>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <Depth>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly M[] <MemberInfos>k__BackingField; //Field offset: 0x0

	public int Capacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int Count
	{
		 get { } //Length: 26
	}

	public int Depth
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"attribute", "memberInfo"})]
	public ValueTuple<A, M> Item
	{
		 get { } //Length: 56
	}

	public M[] MemberInfos
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DependencyAttributeCollectionBase<A, M> Parent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static DependencyAttributeCollectionBase`2() { }

	protected DependencyAttributeCollectionBase`2(Type type, DependencyAttributeCollectionBase<A, M> parent) { }

	protected DependencyAttributeCollectionBase`2(Type type) { }

	protected override M[] CreateMemberInfos(Type type, BindingFlags bindingFlags) { }

	[CompilerGenerated]
	public int get_Capacity() { }

	public int get_Count() { }

	[CompilerGenerated]
	public int get_Depth() { }

	public ValueTuple<A, M> get_Item(int index) { }

	[CompilerGenerated]
	public M[] get_MemberInfos() { }

	[CompilerGenerated]
	public DependencyAttributeCollectionBase<A, M> get_Parent() { }

	[CompilerGenerated]
	public Type get_Type() { }

	protected static bool MethodPredicate(MethodInfo methodInfo) { }

	protected abstract void OnValidate(A attribute, M memberInfo) { }

	protected override bool Predicate(MemberInfo memberInfo) { }

	protected override bool Predicate(A attribute) { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<System-ValueTuple<A,M>>-GetEnumerator>d__32))]
	private override IEnumerator<ValueTuple`2<A, M>> System.Collections.Generic.IEnumerable<System.ValueTuple<A,M>>.GetEnumerator() { }

	[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__33))]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private bool Validate(A attribute, M memberInfo) { }

}

