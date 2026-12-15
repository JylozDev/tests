namespace Tripolygon.UModelerX.Runtime;

public class CommandSetResolution : HistoryCommand
{
	public int size; //Field offset: 0x20

	public CommandSetResolution() { }

	public CommandSetResolution(int resolution) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

}

