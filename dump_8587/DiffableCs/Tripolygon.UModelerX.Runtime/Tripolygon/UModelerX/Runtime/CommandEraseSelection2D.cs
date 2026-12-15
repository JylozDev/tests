namespace Tripolygon.UModelerX.Runtime;

public class CommandEraseSelection2D : HistoryCommand
{
	public Byte[] beforeTextureBytes; //Field offset: 0x20
	public Byte[] afterTextureBytes; //Field offset: 0x28
	public int textureResolution; //Field offset: 0x30
	[SerializeField]
	private SelectionSnapshot selectionBeforeSnapshot; //Field offset: 0x38

	public CommandEraseSelection2D() { }

	public CommandEraseSelection2D(int layerid, string channel, Byte[] beforeTextureBytes, Byte[] afterTextureBytes, int resolution, SelectionSnapshot selectionBefore = null) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

}

