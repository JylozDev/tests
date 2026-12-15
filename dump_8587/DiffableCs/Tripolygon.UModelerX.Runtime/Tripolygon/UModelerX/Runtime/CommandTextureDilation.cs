namespace Tripolygon.UModelerX.Runtime;

public class CommandTextureDilation : HistoryCommand
{
	public int dilationpixel; //Field offset: 0x20

	public CommandTextureDilation() { }

	public CommandTextureDilation(int layerid, string channel, int dilationPixel) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	private void TextureDilation(TexturePaintData texturePaintData, int layerid, string channel, int dilationPixelCount = 8, bool clearEdge = true) { }

}

