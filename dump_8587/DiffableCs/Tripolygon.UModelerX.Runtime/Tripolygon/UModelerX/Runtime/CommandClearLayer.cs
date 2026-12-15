namespace Tripolygon.UModelerX.Runtime;

public class CommandClearLayer : HistoryCommand
{
	public Color color; //Field offset: 0x20

	public CommandClearLayer() { }

	public CommandClearLayer(int layerid, string channel, Color color) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

}

