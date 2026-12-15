namespace Tripolygon.UModeler.Models;

internal abstract class OnPropertyEventAttributeCollection : DependencyAttributeCollectionBase<T, MethodInfo>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, ValueTuple`2<T, MethodInfo>[]>, IEnumerable`1<ValueTuple`2<T, MethodInfo>>> <>9__4_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<ValueTuple`2<T, MethodInfo>> <Validate>b__4_0(KeyValuePair<String, ValueTuple`2<T, MethodInfo>[]> item) { }

	}

	private readonly Dictionary<String, List`1<MethodInfo>> itemByPropertyName; //Field offset: 0x0

	protected OnPropertyEventAttributeCollection`1(Type type, OnPropertyEventAttributeCollection<T> parent) { }

	public void Invoke(PropertyInstance instance, V value, string propertyName) { }

	protected virtual void OnValidate(T attribute, MethodInfo memberInfo) { }

	private static void Validate(IReadOnlyDictionary<String, ValueTuple`2<T, MethodInfo>[]> itemByPropertyName, BindingFlags bindingFlags, Type type) { }

	private static void ValidateMethodInfo(T attribute, MethodInfo methodInfo, PropertyInfo propertyInfo) { }

}

