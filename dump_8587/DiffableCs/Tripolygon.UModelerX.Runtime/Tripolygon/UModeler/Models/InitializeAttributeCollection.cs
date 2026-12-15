namespace Tripolygon.UModeler.Models;

internal sealed class InitializeAttributeCollection : DependencyAttributeCollectionBase<ManagedAttribute>
{
	private class Initializer : IDisposable
	{
		private readonly PropertyInstance instance; //Field offset: 0x10

		public Initializer(PropertyInstance instance) { }

		public override void Dispose() { }

	}

	private static readonly Dictionary<Type, InitializeAttributeCollection> instanceByType; //Field offset: 0x0
	private readonly InitializeAttributeCollection[] items; //Field offset: 0x40

	private static InitializeAttributeCollection() { }

	private InitializeAttributeCollection(Type type, InitializeAttributeCollection parent) { }

	public static InitializeAttributeCollection Get(Type type) { }

	private static InitializeAttributeCollection[] Initialize(in InitializeAttributeCollection[] items, InitializeAttributeCollection current) { }

	public static IDisposable Invoke(PropertyInstance instance) { }

	private void InvokMethod(PropertyInstance instance) { }

	private void InvokMethod(PropertyInstance instance, MemberInfo memberInfo) { }

	protected virtual void OnValidate(ManagedAttribute attribute, MemberInfo memberInfo) { }

	protected virtual bool Predicate(ManagedAttribute attribute) { }

	private static void ValidateFieldInfo(ManagedAttribute attribute, FieldInfo fieldInfo) { }

	private static void ValidateMethodInfo(ManagedAttribute attribute, MethodInfo methodInfo) { }

}

