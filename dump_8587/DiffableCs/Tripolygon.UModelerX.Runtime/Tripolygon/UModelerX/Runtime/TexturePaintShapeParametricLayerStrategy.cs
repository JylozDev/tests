namespace Tripolygon.UModelerX.Runtime;

internal sealed class TexturePaintShapeParametricLayerStrategy : ITexturePaintParametricLayerStrategy
{

	public TexturePaintShapeParametricLayerStrategy() { }

	public override Vector2[] GetBaseQuad(TexturePaintLayer layer) { }

	private static void GetDashGapLength(int strokeStyle, float strokeWidth, out float dashLength, out float gapLength) { }

	public override void RenderContent(TexturePaintLayer layer, RenderTexture target) { }

	private static Vector2 SnapShapePointToPixelGrid(Vector2 textureSpacePoint) { }

}

