//Type is in global namespace

[AddComponentMenu("Wwise/Spatial Audio/AkEarlyReflections")]
[DisallowMultipleComponent]
[RequireComponent(typeof(AkGameObj))]
public class AkEarlyReflections : MonoBehaviour
{
	[Tooltip("The early reflections auxiliary bus for all sounds playing on this particular game object. The early reflection auxiliary bus specified in the authoring tool has precedence.")]
	public AuxBus reflectionsAuxBus; //Field offset: 0x20
	[Range(0, 1)]
	[Tooltip("The early reflections send volume for all sounds playing on this particular game object. It is combined with the early reflections volume specified in the authoring tool.")]
	public float reflectionsVolume; //Field offset: 0x28

	public AkEarlyReflections() { }

	private void OnEnable() { }

	public void SetEarlyReflectionsVolume(float volume) { }

}

