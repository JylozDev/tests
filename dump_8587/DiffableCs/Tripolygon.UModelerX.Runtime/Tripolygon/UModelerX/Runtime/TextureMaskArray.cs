namespace Tripolygon.UModelerX.Runtime;

public class TextureMaskArray
{
	private Texture2DContainer textureContainer; //Field offset: 0x10

	public Texture Texture
	{
		 get { } //Length: 11
	}

	public TextureMaskArray() { }

	public void BakeTexture(Byte[] polygonList) { }

	private int CalculateTextureSize(int polygonListLength) { }

	private Color32[] CreateColorArray(Byte[] polygonList, int textureSize) { }

	private void CreateOrUpdateTexture(int textureSize, Color32[] colorArray) { }

	public void Dispose() { }

	public Texture get_Texture() { }

	private void ReleaseTextureIfSizeChanged(int newTextureSize) { }

}

