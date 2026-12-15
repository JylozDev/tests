namespace Tripolygon.UModeler.Models;

public static class UMUtility
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static MatchEvaluator <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetDisplayName>b__3_0(Match item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public string item; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal bool <GetDependencies>b__0(UMPropertyDescriptor i) { }

	}

	[CompilerGenerated]
	private sealed class <GetDependencies>d__10 : IEnumerable<UMPropertyDescriptor>, IEnumerable, IEnumerator<UMPropertyDescriptor>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private UMPropertyDescriptor <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private UMPropertyDescriptor descriptor; //Field offset: 0x28
		public UMPropertyDescriptor <>3__descriptor; //Field offset: 0x30
		private IEnumerable<UMPropertyDescriptor> nodes; //Field offset: 0x38
		public IEnumerable<UMPropertyDescriptor> <>3__nodes; //Field offset: 0x40
		private String[] <>7__wrap1; //Field offset: 0x48
		private int <>7__wrap2; //Field offset: 0x50

		private override UMPropertyDescriptor System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.UMPropertyDescriptor>.Current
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
		public <GetDependencies>d__10(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<UMPropertyDescriptor> System.Collections.Generic.IEnumerable<Tripolygon.UModeler.Models.UMPropertyDescriptor>.GetEnumerator() { }

		[DebuggerHidden]
		private override UMPropertyDescriptor System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.UMPropertyDescriptor>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private const string defaultCategory = "Misc"; //Field offset: 0x0

	public static void AttachPropertyChangedEvent(object obj, PropertyChangedEventHandler handler) { }

	public static void AttachPropertyChangedEvent(Type staticType, PropertyChangedEventHandler handler) { }

	public static void DetachPropertyChangedEvent(Type staticType, PropertyChangedEventHandler handler) { }

	public static void DetachPropertyChangedEvent(object obj, PropertyChangedEventHandler handler) { }

	public static object GetActualValue(PropertyInfo propertyInfo, object value) { }

	public static BindingFlags GetBindingFlags(Type type) { }

	public static string GetCategory(PropertyInfo propertyInfo) { }

	public static UMPropertyGroupAttribute GetClassAttribute(Type declaringType) { }

	public static string GetComment(PropertyInfo propertyInfo) { }

	public static string GetContextName(Type declaringType) { }

	[IteratorStateMachine(typeof(<GetDependencies>d__10))]
	public static IEnumerable<UMPropertyDescriptor> GetDependencies(IEnumerable<UMPropertyDescriptor> nodes, UMPropertyDescriptor descriptor) { }

	public static Type GetDescriptorType(PropertyInfo propertyInfo) { }

	public static string GetDisplayName(PropertyInfo propertyInfo) { }

	public static string GetDisplayName(string name) { }

	public static string GetName(PropertyInfo propertyInfo) { }

	public static IUMPropertyAttribute GetPropertyAttribute(PropertyInfo propertyInfo) { }

	public static string GetShortcutID(PropertyInfo propertyInfo) { }

	public static bool HasPropertyChangedEvent(Type staticType) { }

	public static bool IsStaticClass(Type staticType) { }

	public static IEnumerable<UMPropertyDescriptor> TopologicalSort(IEnumerable<UMPropertyDescriptor> nodes, Func<UMPropertyDescriptor, IEnumerable`1<UMPropertyDescriptor>> dependencies) { }

	public static void ValidateEventName(Type staticType, string eventName) { }

	public static void ValidatePropertyClass(object obj) { }

	public static void ValidatePropertyClass(Type staticType) { }

	public static void ValidatePropertyName(Type staticType, string propertyName) { }

	public static void ValidatePropertyValue(Type staticType, string propertyName, object value) { }

	public static void ValidateStaticType(Type staticType) { }

	public static bool VerifyPropertyClass(object obj) { }

	public static bool VerifyPropertyClass(Type staticType) { }

	private static void Visit(UMXPropertyDescriptor item, Func<UMXPropertyDescriptor, IEnumerable`1<UMXPropertyDescriptor>> getDependencies, List<UMXPropertyDescriptor> sorted, Dictionary<UMXPropertyDescriptor, Boolean> visited) { }

}

