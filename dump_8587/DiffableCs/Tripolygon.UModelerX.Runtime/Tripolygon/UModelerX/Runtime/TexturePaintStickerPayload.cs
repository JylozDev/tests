namespace Tripolygon.UModelerX.Runtime;

public class TexturePaintStickerPayload
{
	public Vector3 decalnormal; //Field offset: 0x10
	public Vector3 decalsize; //Field offset: 0x1C
	public float decalrotation; //Field offset: 0x28
	public Vector3 decalposition; //Field offset: 0x2C
	public Vector3 cameraposition; //Field offset: 0x38
	public Vector3 cameradirection; //Field offset: 0x44
	public bool iso; //Field offset: 0x50
	public float decalSizeAspectRatio; //Field offset: 0x54

	public TexturePaintStickerPayload() { }

	public TexturePaintStickerPayload Clone() { }

}

