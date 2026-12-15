namespace Utils.BakedLighting.Lightmaps;

[ExecuteInEditMode]
public class SceneLightmapDataApplier : MonoBehaviour
{
	public LightmappedRenderersData LightmappedRenderersData; //Field offset: 0x20
	public MixedLightsData MixedLightsData; //Field offset: 0x28

	public SceneLightmapDataApplier() { }

	private void OnDestroy() { }

	private void Start() { }

}

