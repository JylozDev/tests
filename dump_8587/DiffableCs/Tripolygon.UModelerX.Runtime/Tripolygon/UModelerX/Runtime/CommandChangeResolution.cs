namespace Tripolygon.UModelerX.Runtime;

public class CommandChangeResolution : HistoryCommand
{
	public int resolution; //Field offset: 0x20
	public int width; //Field offset: 0x24
	public int height; //Field offset: 0x28

	public CommandChangeResolution() { }

	public CommandChangeResolution(int newResolution) { }

	public CommandChangeResolution(int width, int height) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

}

