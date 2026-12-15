namespace Tripolygon.UModelerX.Runtime;

public interface ITexturePaintParametricLayerStrategy
{

	public Vector2[] GetBaseQuad(TexturePaintLayer layer) { }

	public void RenderContent(TexturePaintLayer layer, RenderTexture target) { }

}

