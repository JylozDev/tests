namespace Game.Battle.TrafficLights;

public class TrafficLightTypedMaterial
{
	public Material Material; //Field offset: 0x10
	public TrafficLightType TrafficLightType; //Field offset: 0x18
	public MeshRenderer[] MeshRenderers; //Field offset: 0x20

	public TrafficLightTypedMaterial(Material material, TrafficLightType trafficLightType, MeshRenderer[] meshRenderers) { }

}

