namespace Tripolygon.UModelerX.Runtime;

public static class TexturePaintParametricLayerStrategyRegistry
{
	private static readonly ITexturePaintParametricLayerStrategy TextStrategy; //Field offset: 0x0
	private static readonly ITexturePaintParametricLayerStrategy ShapeStrategy; //Field offset: 0x8

	private static TexturePaintParametricLayerStrategyRegistry() { }

	public static ITexturePaintParametricLayerStrategy Get(TexturePaintLayer layer) { }

}

