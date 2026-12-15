namespace Tripolygon.UModelerX.Runtime;

public class CommandClearColor : HistoryCommand
{
	public Color color; //Field offset: 0x20
	public int size; //Field offset: 0x30

	public CommandClearColor() { }

	public CommandClearColor(int layerid, string channel, Color color, int resolution) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

}

