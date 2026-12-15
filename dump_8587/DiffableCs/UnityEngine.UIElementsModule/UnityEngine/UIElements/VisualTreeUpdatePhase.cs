namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal enum VisualTreeUpdatePhase : int
{
	Bindings = 0,
	DataBinding = 1,
	Animation = 2,
	Styles = 3,
	Layout = 4,
	TransformClip = 5,
	Repaint = 6,
	Authoring = 7,
	Count = 8,
}

