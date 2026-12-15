namespace Utils.LensFlareCullingSystem;

[CreateAssetMenu(fileName = "LensFlareSettings", menuName = "ScriptableObjects/LensFlare/LensFlareCullingSettings")]
public class LensFlareCullingSettings : ScriptableObject
{
	[SerializeField]
	private bool _isCullingNeeded; //Field offset: 0x18
	[SerializeField]
	private float _disableDistance; //Field offset: 0x1C
	[SerializeField]
	private float _falloffStartDistance; //Field offset: 0x20

	public LensFlareCullingSettings() { }

	public LensFlareSettingsData ToData() { }

}

