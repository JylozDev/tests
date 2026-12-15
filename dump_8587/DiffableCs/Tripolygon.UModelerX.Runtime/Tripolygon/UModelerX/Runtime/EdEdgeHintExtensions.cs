namespace Tripolygon.UModelerX.Runtime;

[Extension]
public static class EdEdgeHintExtensions
{

	[Extension]
	public static bool CheckHint(EdEdgeHint hint, EdEdgeHint checker) { }

	[Extension]
	public static void MarkHint(ref EdEdgeHint hint, EdEdgeHint marker) { }

	[Extension]
	public static bool ResetHint(ref EdEdgeHint hint, EdEdgeHint resetHint) { }

}

