namespace UnityEngine.UIElements;

[Flags]
public enum CallbackOptions : int
{
	Default = 0,
	TrickleDown = 1,
	IncludeDisabled = 2,
	Once = 4,
	Removable = 8,
}

