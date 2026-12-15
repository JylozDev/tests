namespace System.Reflection;

[Flags]
public enum ResourceLocation : int
{
	ContainedInAnotherAssembly = 2,
	ContainedInManifestFile = 4,
	Embedded = 1,
}

