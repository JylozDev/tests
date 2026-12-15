namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct TexturePaintTextPayloadDataPack
{
	[Key(0)]
	public string textContent; //Field offset: 0x0
	[Key(1)]
	public string textFontIdentifier; //Field offset: 0x8
	[Key(2)]
	public int textFontSize; //Field offset: 0x10
	[Key(3)]
	public bool textBold; //Field offset: 0x14
	[Key(4)]
	public bool textItalic; //Field offset: 0x15
	[Key(5)]
	public int textAlignment; //Field offset: 0x18
	[Key(6)]
	public Vector4 textColor; //Field offset: 0x1C
	[Key(7)]
	public Vector4 textBoxRect; //Field offset: 0x2C

	public void ApplyTo(TexturePaintLayer layer) { }

	public void CopyFrom(TexturePaintLayer layer) { }

}

