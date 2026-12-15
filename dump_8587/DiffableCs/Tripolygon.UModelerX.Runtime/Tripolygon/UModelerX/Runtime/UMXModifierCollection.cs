namespace Tripolygon.UModelerX.Runtime;

[DefaultMember("Item")]
public class UMXModifierCollection : IList<UMXModifier>, ICollection<UMXModifier>, IEnumerable<UMXModifier>, IEnumerable, INotifyCollectionChanged, INotifyPropertyChanged, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UMXModifier, Boolean> <>9__38_0; //Field offset: 0x8
		public static Predicate<UMXModifier> <>9__51_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <CheckLoadObject>b__51_0(UMXModifier a) { }

		internal bool <Initialize>b__38_0(UMXModifier a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public Guid modifierID; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		internal bool <get_Item>b__0(UMXModifier item) { }

	}

	[CompilerGenerated]
	private sealed class <System-Collections-Generic-IEnumerable<Tripolygon-UModelerX-Runtime-UMXModifier>-GetEnumerator>d__43 : IEnumerator<UMXModifier>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private UMXModifier <>2__current; //Field offset: 0x18
		public UMXModifierCollection <>4__this; //Field offset: 0x20
		private Enumerator<UMXModifier> <>7__wrap1; //Field offset: 0x28

		private override UMXModifier System.Collections.Generic.IEnumerator<Tripolygon.UModelerX.Runtime.UMXModifier>.Current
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
		public <System-Collections-Generic-IEnumerable<Tripolygon-UModelerX-Runtime-UMXModifier>-GetEnumerator>d__43(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override UMXModifier System.Collections.Generic.IEnumerator<Tripolygon.UModelerX.Runtime.UMXModifier>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <System-Collections-IEnumerable-GetEnumerator>d__44 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UMXModifierCollection <>4__this; //Field offset: 0x20
		private Enumerator<UMXModifier> <>7__wrap1; //Field offset: 0x28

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
		public <System-Collections-IEnumerable-GetEnumerator>d__44(int <>1__state) { }

		private void <>m__Finally1() { }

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

	[SerializeReference]
	private List<UMXModifier> modifierList; //Field offset: 0x10
	private readonly SuppressibleObservableCollection<UMXModifier> modifiers; //Field offset: 0x18
	[SerializeField]
	private int currentIndex; //Field offset: 0x20
	private UMXModifier currentModifier; //Field offset: 0x28
	private UModelerXEditableMesh modelerMesh; //Field offset: 0x30
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x38
	private List<UMXModifier> stackModifierList; //Field offset: 0x40

	public override event NotifyCollectionChangedEventHandler CollectionChanged
	{
		 add { } //Length: 42
		 remove { } //Length: 42
	}

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override int Count
	{
		 get { } //Length: 68
	}

	public int CurrentIndex
	{
		 get { } //Length: 4
		 set { } //Length: 499
	}

	public UMXModifier CurrentItem
	{
		 get { } //Length: 5
		 set { } //Length: 628
	}

	public override UMXModifier Item
	{
		 get { } //Length: 81
		 set { } //Length: 62
	}

	public UMXModifier Item
	{
		 get { } //Length: 200
	}

	public UModelerXEditableMesh ModelerMesh
	{
		 get { } //Length: 5
	}

	private override bool System.Collections.Generic.ICollection<Tripolygon.UModelerX.Runtime.UMXModifier>.IsReadOnly
	{
		private get { } //Length: 3
	}

	internal UMXModifierCollection() { }

	public override void Add(UMXModifier item) { }

	public override void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public IDisposable BeginSuppressNotifications() { }

	internal bool CheckLoadObject() { }

	public override void Clear() { }

	public override bool Contains(UMXModifier item) { }

	internal UMXModifier DeserializeInsertModifier(UModelerXEditableMesh modelerMesh, int insertIndex, string modifierClassName) { }

	internal UMXModifier DeserializeInsertModifier(UModelerXEditableMesh modelerMesh, int insertIndex, Type ModifierType) { }

	public override int get_Count() { }

	public int get_CurrentIndex() { }

	public UMXModifier get_CurrentItem() { }

	public override UMXModifier get_Item(int index) { }

	public UMXModifier get_Item(Guid modifierID) { }

	public UModelerXEditableMesh get_ModelerMesh() { }

	public override int IndexOf(UMXModifier item) { }

	internal void Initialize(UModelerXEditableMesh modelerMesh) { }

	public override void Insert(int index, UMXModifier item) { }

	protected void InvokePropertyChangedEvent(string propertyName) { }

	private void Modifiers_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) { }

	public void Move(int oldIndex, int newIndex) { }

	public void NotifyReset() { }

	internal void OnDuplicate(UModelerXEditableMesh inModeler) { }

	protected override void OnPropertyChanged(PropertyChangedEventArgs e) { }

	public void PopModifierList() { }

	public void PushModifierList() { }

	internal void Release() { }

	public override bool Remove(UMXModifier item) { }

	public override void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public override void RemoveAt(int index) { }

	public void set_CurrentIndex(int value) { }

	public void set_CurrentItem(UMXModifier value) { }

	public override void set_Item(int index, UMXModifier value) { }

	public void SetCurrentIndex(int index) { }

	private override void System.Collections.Generic.ICollection<Tripolygon.UModelerX.Runtime.UMXModifier>.CopyTo(UMXModifier[] array, int arrayIndex) { }

	private override bool System.Collections.Generic.ICollection<Tripolygon.UModelerX.Runtime.UMXModifier>.get_IsReadOnly() { }

	[IteratorStateMachine(typeof(<System-Collections-Generic-IEnumerable<Tripolygon-UModelerX-Runtime-UMXModifier>-GetEnumerator>d__43))]
	private override IEnumerator<UMXModifier> System.Collections.Generic.IEnumerable<Tripolygon.UModelerX.Runtime.UMXModifier>.GetEnumerator() { }

	[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__44))]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

