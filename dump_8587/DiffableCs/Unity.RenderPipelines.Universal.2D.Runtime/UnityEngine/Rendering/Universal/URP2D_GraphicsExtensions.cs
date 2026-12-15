namespace UnityEngine.Rendering.Universal;

[Extension]
public static class URP2D_GraphicsExtensions
{

	[Extension]
	public static SpriteMaskInteraction GetSpriteMaskInteraction(MeshRenderer meshRenderer) { }

	[Extension]
	public static SpriteMaskInteraction GetSpriteMaskInteraction(SkinnedMeshRenderer skinnedMeshRenderer) { }

	[Extension]
	public static void SetSpriteMaskInteraction(MeshRenderer meshRenderer, SpriteMaskInteraction maskInteraction) { }

	[Extension]
	public static void SetSpriteMaskInteraction(SkinnedMeshRenderer skinnedMeshRenderer, SpriteMaskInteraction maskInteraction) { }

}

