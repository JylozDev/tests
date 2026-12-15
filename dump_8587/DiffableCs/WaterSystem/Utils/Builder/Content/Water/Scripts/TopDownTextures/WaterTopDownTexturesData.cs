namespace Utils.Builder.Content.Water.Scripts.TopDownTextures;

public class WaterTopDownTexturesData : ScriptableObject
{
	public Texture2D DistanceToShoreTexture; //Field offset: 0x18
	public Vector4 MinMaxDistance; //Field offset: 0x20
	public Texture2D VoronoiNoisesTexture; //Field offset: 0x30

	public WaterTopDownTexturesData() { }

}

