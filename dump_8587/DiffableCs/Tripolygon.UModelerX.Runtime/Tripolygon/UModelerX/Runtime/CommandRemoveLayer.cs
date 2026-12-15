namespace Tripolygon.UModelerX.Runtime;

public class CommandRemoveLayer : HistoryCommand
{
	public int current_order; //Field offset: 0x20
	public Type layertype; //Field offset: 0x24
	public string layername; //Field offset: 0x28
	public int group; //Field offset: 0x30

	public CommandRemoveLayer() { }

	public CommandRemoveLayer(int layerid, Type layertype, string layername, int group, int current_order) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

}

