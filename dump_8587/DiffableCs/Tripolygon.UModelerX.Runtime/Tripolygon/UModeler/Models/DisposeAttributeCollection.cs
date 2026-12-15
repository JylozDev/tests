namespace Tripolygon.UModeler.Models;

internal sealed class DisposeAttributeCollection : DependencyAttributeCollectionBase<ManagedAttribute>
{
	private static readonly Dictionary<Type, DisposeAttributeCollection> instanceByType; //Field offset: 0x0

	private static DisposeAttributeCollection() { }

	private DisposeAttributeCollection(Type type, DisposeAttributeCollection parent) { }

	public static DisposeAttributeCollection Get(Type type) { }

	public static void Invoke(PropertyInstance instance) { }

	private void InvokeMethod(PropertyInstance instance) { }

	private void InvokeMethod(PropertyInstance instance, MemberInfo memberInfo) { }

	protected virtual void OnValidate(ManagedAttribute attribute, MemberInfo memberInfo) { }

	protected virtual bool Predicate(ManagedAttribute attribute) { }

	private static void ValidateFieldInfo(ManagedAttribute attribute, FieldInfo fieldInfo) { }

	private static void ValidateMethodInfo(ManagedAttribute attribute, MethodInfo methodInfo) { }

}

