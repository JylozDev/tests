namespace Utils.Grass.Scripts.Editor;

public class PrototypeSettingsViewDescription
{
	public PrototypeViewDescription Prototype; //Field offset: 0x10
	public List<InstancedPrototypeLodSettings> Lods; //Field offset: 0x18
	[SerializeField]
	private bool _overrideDistancesAndLodSwitch; //Field offset: 0x20
	[SerializeField]
	private float2 _visibleDistance; //Field offset: 0x24
	[SerializeField]
	private float _lodSwitchOffsetDistance; //Field offset: 0x2C

	public PrototypeSettingsViewDescription() { }

	public float LodSwitchOffsetHalfDistance(PrototypesSettingsViewDescriptions prototypesSettingsViewDescriptions) { }

	public float2 VisibleDistance(PrototypesSettingsViewDescriptions prototypesSettingsViewDescriptions) { }

}

