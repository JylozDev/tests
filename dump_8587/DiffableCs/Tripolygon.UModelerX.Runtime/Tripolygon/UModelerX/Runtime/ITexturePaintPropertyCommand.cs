namespace Tripolygon.UModelerX.Runtime;

public interface ITexturePaintPropertyCommand
{

	public TexturePaintData PropertyPaintData
	{
		 get { } //Length: 0
	}

	public void CommandExecute() { }

	public TexturePaintData get_PropertyPaintData() { }

}

