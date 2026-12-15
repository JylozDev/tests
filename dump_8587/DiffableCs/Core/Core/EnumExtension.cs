namespace Core;

[Extension]
public static class EnumExtension
{

	[Extension]
	public static TDescription Description(IdentifiedProperty<TDescription> identifiedProperty, ReadOnlyEnum<TDescription> enum) { }

}

