namespace UnityEngine.Rendering.Universal;

internal interface ILight2DCullResult
{

	public List<Light2D> visibleLights
	{
		 get { } //Length: 0
	}

	public HashSet<ShadowCasterGroup2D> visibleShadows
	{
		 get { } //Length: 0
	}

	public List<Light2D> get_visibleLights() { }

	public HashSet<ShadowCasterGroup2D> get_visibleShadows() { }

	public LightStats GetLightStatsByLayer(int layerID, ref LayerBatch layer) { }

	public bool IsSceneLit() { }

}

