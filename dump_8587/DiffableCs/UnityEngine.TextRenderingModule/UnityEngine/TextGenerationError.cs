namespace UnityEngine;

[Flags]
internal enum TextGenerationError : int
{
	None = 0,
	CustomSizeOnNonDynamicFont = 1,
	CustomStyleOnNonDynamicFont = 2,
	NoFont = 4,
}

