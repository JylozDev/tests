namespace Tripolygon.UModelerX.Runtime;

public class CommandFillPolygon : HistoryCommand
{
	public Byte[] polygonlist; //Field offset: 0x20
	public bool erasemode; //Field offset: 0x28
	public bool meshmode; //Field offset: 0x29
	public Color color; //Field offset: 0x2C
	public RenderTexture selectionMask; //Field offset: 0x40
	public Vector2 selectionMaskOffset; //Field offset: 0x48
	[SerializeField]
	private SelectionSnapshot selectionBeforeSnapshot; //Field offset: 0x50
	public Byte[] selectionBeforeContentBytes; //Field offset: 0x58

	public CommandFillPolygon() { }

	public CommandFillPolygon(int layerid, string channel, Byte[] polygonlist, Color color, bool erasemode, bool meshmode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null, SelectionSnapshot selectionBefore = null) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	private static void ReleaseAndDestroyRecreatedMask(RenderTexture rt) { }

}

