namespace Utils.Grass.Scripts.Data;

[PreferBinarySerialization]
public class GrassData : ScriptableObject
{
	public InstancesPerPrototype[] InstancesPerPrototype; //Field offset: 0x18
	public Texture2D GrassOnTerrainTexture; //Field offset: 0x20
	public Vector4 GrassOnTerrainTextureParams; //Field offset: 0x28
	public Vector4 GrassOnTerrainTextureParams2; //Field offset: 0x38

	public GrassData() { }

}

