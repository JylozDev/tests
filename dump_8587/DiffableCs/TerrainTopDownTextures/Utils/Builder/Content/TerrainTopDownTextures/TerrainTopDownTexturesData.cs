namespace Utils.Builder.Content.TerrainTopDownTextures;

public class TerrainTopDownTexturesData : ScriptableObject
{
	public Texture2D TerrainHeightTexture; //Field offset: 0x18
	public Vector4 TerrainCameraPositionAndAreaExtents; //Field offset: 0x20
	public Vector2 TerrainHeightMinMax; //Field offset: 0x30

	public TerrainTopDownTexturesData() { }

}

