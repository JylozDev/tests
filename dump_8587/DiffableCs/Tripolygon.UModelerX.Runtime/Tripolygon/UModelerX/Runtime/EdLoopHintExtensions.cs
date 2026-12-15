namespace Tripolygon.UModelerX.Runtime;

[Extension]
public static class EdLoopHintExtensions
{

	[Extension]
	public static bool CheckHint(EdLoopHint hint, EdLoopHint checker) { }

	[Extension]
	public static void MarkHint(ref EdLoopHint hint, EdLoopHint marker) { }

	[Extension]
	public static bool ResetHint(ref EdLoopHint hint, EdLoopHint resetHint) { }

}

