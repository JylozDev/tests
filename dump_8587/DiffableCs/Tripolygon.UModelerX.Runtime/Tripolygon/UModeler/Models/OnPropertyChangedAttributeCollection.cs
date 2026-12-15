namespace Tripolygon.UModeler.Models;

internal sealed class OnPropertyChangedAttributeCollection : OnPropertyEventAttributeCollection<OnPropertyChangedAttribute>
{
	private static readonly Dictionary<Type, OnPropertyChangedAttributeCollection> instanceByType; //Field offset: 0x0

	private static OnPropertyChangedAttributeCollection() { }

	private OnPropertyChangedAttributeCollection(Type type, OnPropertyChangedAttributeCollection parent) { }

	public static OnPropertyChangedAttributeCollection Get(Type type) { }

}

