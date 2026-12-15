namespace System.Reflection;

[Flags]
internal enum ManifestResourceAttributes : int
{
	Public = 1,
	Private = 2,
	VisibilityMask = 7,
}

