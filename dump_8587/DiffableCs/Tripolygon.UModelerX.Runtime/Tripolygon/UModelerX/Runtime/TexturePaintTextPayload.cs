namespace Tripolygon.UModelerX.Runtime;

public class TexturePaintTextPayload
{
	public string textContent; //Field offset: 0x10
	public string textFontIdentifier; //Field offset: 0x18
	public int textFontSize; //Field offset: 0x20
	public bool textBold; //Field offset: 0x24
	public bool textItalic; //Field offset: 0x25
	public TextAnchor textAlignment; //Field offset: 0x28
	public Color textColor; //Field offset: 0x2C
	public Vector4 textBoxRect; //Field offset: 0x3C

	public TexturePaintTextPayload() { }

	public TexturePaintTextPayload Clone() { }

}

