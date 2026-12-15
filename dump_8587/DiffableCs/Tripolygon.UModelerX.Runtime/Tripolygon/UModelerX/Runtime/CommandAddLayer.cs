namespace Tripolygon.UModelerX.Runtime;

public class CommandAddLayer : HistoryCommand
{
	public Color color; //Field offset: 0x20
	public Type layertype; //Field offset: 0x30
	public string layername; //Field offset: 0x38
	public int group; //Field offset: 0x40
	public int index; //Field offset: 0x44

	public virtual bool ResetDrawHistoryCount
	{
		 get { } //Length: 3
	}

	public CommandAddLayer() { }

	public CommandAddLayer(Type layertype, int layerid, string name, Color color, int group, int index) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual bool get_ResetDrawHistoryCount() { }

}

