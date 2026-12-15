namespace UnityEngine.Rendering.Universal;

[Flags]
public enum RenderPathCompatibility : int
{
	Forward = 1,
	Deferred = 2,
	ForwardPlus = 4,
	DeferredPlus = 8,
	All = 15,
}

