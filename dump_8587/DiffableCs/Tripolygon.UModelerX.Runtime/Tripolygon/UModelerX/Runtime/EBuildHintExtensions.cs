namespace Tripolygon.UModelerX.Runtime;

[Extension]
public static class EBuildHintExtensions
{

	[Extension]
	public static bool CheckHint(EdBuildHint hint, EdBuildHint checker) { }

	[Extension]
	public static void MarkHint(ref EdBuildHint hint, EdBuildHint marker) { }

	[Extension]
	public static void ResetHint(ref EdBuildHint hint, EdBuildHint resetHint) { }

}

