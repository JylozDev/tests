namespace Tripolygon.UModelerX.Runtime;

public class CommandChangeLayerGroupAndOrder : HistoryCommand
{
	public int nextitem; //Field offset: 0x20
	public int current_order; //Field offset: 0x24
	public int oldgroup; //Field offset: 0x28
	public int group; //Field offset: 0x2C

	public CommandChangeLayerGroupAndOrder() { }

	public CommandChangeLayerGroupAndOrder(int layerid, int group, int nextitem, int current_order, int oldgroup) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

}

