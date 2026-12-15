namespace Tripolygon.UModeler.Models;

internal sealed class OnPropertyChangingAttributeCollection : OnPropertyEventAttributeCollection<OnPropertyChangingAttribute>
{
	private static readonly Dictionary<Type, OnPropertyChangingAttributeCollection> instanceByType; //Field offset: 0x0

	private static OnPropertyChangingAttributeCollection() { }

	private OnPropertyChangingAttributeCollection(Type type, OnPropertyChangingAttributeCollection parent) { }

	public static OnPropertyChangingAttributeCollection Get(Type type) { }

}

