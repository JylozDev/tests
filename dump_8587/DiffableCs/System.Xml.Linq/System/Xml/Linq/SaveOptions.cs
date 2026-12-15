namespace System.Xml.Linq;

[Flags]
public enum SaveOptions : int
{
	None = 0,
	DisableFormatting = 1,
	OmitDuplicateNamespaces = 2,
}

