namespace Tripolygon.UModeler.Models;

internal sealed class ScopeAffectionAttributeCollection : DependencyAttributeCollectionBase<ScopeAffectionAttribute>
{
	private static readonly Dictionary<Type, ScopeAffectionAttributeCollection> instanceByType; //Field offset: 0x0

	private static ScopeAffectionAttributeCollection() { }

	private ScopeAffectionAttributeCollection(Type type, ScopeAffectionAttributeCollection parent) { }

	public static ScopeAffectionAttributeCollection Get(Type type) { }

	protected virtual void OnValidate(ScopeAffectionAttribute attribute, MemberInfo memberInfo) { }

}

