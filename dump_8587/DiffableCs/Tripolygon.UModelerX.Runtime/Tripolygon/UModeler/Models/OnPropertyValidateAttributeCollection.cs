namespace Tripolygon.UModeler.Models;

internal sealed class OnPropertyValidateAttributeCollection : OnPropertyEventAttributeCollection<OnPropertyValidateAttribute>
{
	private static readonly Dictionary<Type, OnPropertyValidateAttributeCollection> instanceByType; //Field offset: 0x0

	private static OnPropertyValidateAttributeCollection() { }

	private OnPropertyValidateAttributeCollection(Type type, OnPropertyValidateAttributeCollection parent) { }

	public static OnPropertyValidateAttributeCollection Get(Type type) { }

}

