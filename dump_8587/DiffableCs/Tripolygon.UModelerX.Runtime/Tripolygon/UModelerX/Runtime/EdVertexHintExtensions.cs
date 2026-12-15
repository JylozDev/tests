namespace Tripolygon.UModelerX.Runtime;

[Extension]
public static class EdVertexHintExtensions
{

	[Extension]
	public static bool CheckHint(EdVertexHint hint, EdVertexHint checker) { }

	[Extension]
	public static void MarkHint(ref EdVertexHint hint, EdVertexHint marker) { }

	[Extension]
	public static bool ResetHint(ref EdVertexHint hint, EdVertexHint resetHint) { }

}

