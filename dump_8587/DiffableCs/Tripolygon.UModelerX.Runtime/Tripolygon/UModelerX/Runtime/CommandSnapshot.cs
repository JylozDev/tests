namespace Tripolygon.UModelerX.Runtime;

public class CommandSnapshot : HistoryCommand
{
	public Byte[] bitmap_image; //Field offset: 0x20
	public int size; //Field offset: 0x28
	public bool isRawFormat; //Field offset: 0x2C
	public int width; //Field offset: 0x30
	public int height; //Field offset: 0x34

	public virtual bool ResetDrawHistoryCount
	{
		 get { } //Length: 3
	}

	public CommandSnapshot() { }

	public CommandSnapshot(int layerid, string channel, Byte[] bitmap_image, int resolution, bool isRawFormat = false) { }

	public CommandSnapshot(int layerid, string channel, Byte[] bitmap_image, int width, int height, bool isRawFormat = false) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual bool get_ResetDrawHistoryCount() { }

}

