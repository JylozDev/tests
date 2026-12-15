namespace Tripolygon.UModelerX.Runtime;

public static class TexturePaintParametricLayerUtility
{

	public static void ApplyMove(TexturePaintLayer layer, Vector2 deltaTextureSpace, int textureWidth, int textureHeight) { }

	public static Vector2[] GetBaseQuad(TexturePaintLayer layer) { }

	public static Matrix4x4 GetContentToWorld(TexturePaintLayer layer) { }

	public static Vector2[] GetTransformedQuad(TexturePaintLayer layer) { }

	public static bool IsRenderableOnChannel(TexturePaintLayer layer, string channel) { }

	private static Vector2 MultiplyPoint(Matrix4x4 matrix, Vector2 point) { }

	public static void RenderParametricContent(TexturePaintLayer layer, RenderTexture target) { }

	public static void ResetTransform(TexturePaintLayer layer) { }

}

