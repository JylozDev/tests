namespace Tripolygon.UModelerX.Runtime;

public class CommandPasteApply2D : HistoryCommand
{
	public Vector2 offsetUV; //Field offset: 0x20
	public Byte[] baseTextureBytes; //Field offset: 0x28
	public Byte[] selectionContentBytes; //Field offset: 0x30
	public int textureResolution; //Field offset: 0x38
	public int selectionMaskResolution; //Field offset: 0x3C
	public Byte[] selectionMaskPixels; //Field offset: 0x40

	public CommandPasteApply2D() { }

	public CommandPasteApply2D(int layerid, string channel, Vector2 offsetUV, Byte[] baseTextureBytes, Byte[] selectionContentBytes, int textureResolution, int selectionMaskResolution, Byte[] selectionMaskPixels) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

}

