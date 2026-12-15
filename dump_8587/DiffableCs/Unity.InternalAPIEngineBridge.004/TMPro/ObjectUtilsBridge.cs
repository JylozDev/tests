namespace TMPro;

[Extension]
public static class ObjectUtilsBridge
{

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	public static void MarkDirty(object obj) { }

}

