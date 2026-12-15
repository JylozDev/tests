namespace System.Xml.Linq;

[Flags]
public enum LoadOptions : int
{
	None = 0,
	PreserveWhitespace = 1,
	SetBaseUri = 2,
	SetLineInfo = 4,
}

