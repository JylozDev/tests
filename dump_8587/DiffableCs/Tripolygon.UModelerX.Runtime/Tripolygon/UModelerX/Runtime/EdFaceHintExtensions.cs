namespace Tripolygon.UModelerX.Runtime;

[Extension]
public static class EdFaceHintExtensions
{

	[Extension]
	public static bool CheckHint(EdFaceHint hint, EdFaceHint checker) { }

	[Extension]
	public static void MarkHint(ref EdFaceHint hint, EdFaceHint marker) { }

	[Extension]
	public static bool ResetHint(ref EdFaceHint hint, EdFaceHint resetHint) { }

}

