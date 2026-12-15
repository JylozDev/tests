namespace UnityEngine.UIElements;

[Flags]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal enum PseudoStates : int
{
	None = 0,
	Active = 1,
	Hover = 2,
	Checked = 8,
	Disabled = 32,
	Focus = 64,
	Root = 128,
}

