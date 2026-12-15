namespace Newtonsoft.Json;

[Flags]
public enum PreserveReferencesHandling : int
{
	None = 0,
	Objects = 1,
	Arrays = 2,
	All = 3,
}

