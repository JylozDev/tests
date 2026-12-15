namespace Tripolygon.UModelerX.Runtime;

public class CommandFillFlood : HistoryCommand
{
	public Byte[] floodMask; //Field offset: 0x20
	public int resolution; //Field offset: 0x28
	public Color color; //Field offset: 0x2C
	public bool erasemode; //Field offset: 0x3C
	public RenderTexture selectionMask; //Field offset: 0x40
	public Vector2 selectionMaskOffset; //Field offset: 0x48
	[SerializeField]
	private SelectionSnapshot selectionBeforeSnapshot; //Field offset: 0x50
	public Byte[] selectionBeforeContentBytes; //Field offset: 0x58

	public CommandFillFlood() { }

	public CommandFillFlood(int layerid, string channel, Byte[] floodMask, int resolution, Color color, bool erasemode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null, SelectionSnapshot selectionBefore = null) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	private static void ReleaseAndDestroyRecreatedMask(RenderTexture rt) { }

}

