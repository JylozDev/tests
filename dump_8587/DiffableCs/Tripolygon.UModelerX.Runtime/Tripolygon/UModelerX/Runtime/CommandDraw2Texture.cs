namespace Tripolygon.UModelerX.Runtime;

public class CommandDraw2Texture : HistoryCommand
{
	public Byte[] bitmap_image; //Field offset: 0x20

	public CommandDraw2Texture() { }

	public CommandDraw2Texture(int layerid, string channel, Byte[] bitmap_image) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

}

