//Type is in global namespace

[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
public class AkSpatialAudioEmitter : MonoBehaviour
{
	[Header("Early Reflections")]
	[Tooltip("(DEPRECATED) As of 2019.2, the early reflections auxiliary bus can be set per sound, in the Authoring tool, or per game object, with the AkEarlyReflections component.")]
	public AuxBus reflectAuxBus; //Field offset: 0x20
	[Tooltip("(DEPRECATED) As of 2019.2, the Reflection Max Path Length is set by the sound's Attenuation Max Distance value in the Authoring tool.")]
	public float reflectionMaxPathLength; //Field offset: 0x28
	[Range(0, 1)]
	[Tooltip("(DEPRECATED) As of 2019.2, the early reflections send volume can be set per sound, in the Authoring tool, or for all sunds playing on a game object, with the AkEarlyReflections component.")]
	public float reflectionsAuxBusGain; //Field offset: 0x2C
	[Tooltip("(DEPRECATED) As of 2019.2, the Reflection Order is set in the Spatial Audio Initialization Settings.")]
	public uint reflectionsOrder; //Field offset: 0x30
	[Header("Rooms")]
	[Tooltip("(DEPRECATED) As of 2019.2, the Room Reverb Aux Bus Gain is set by the Game-Defined Auxiliary Sends Volume in the Sound Property Editor in the Authoring tool.")]
	public float roomReverbAuxBusGain; //Field offset: 0x34
	[Header("Geometric Diffraction")]
	[Tooltip("(DEPRECATED) As of 2019.2, diffraction is enabled in the Sound Property Editor in the Authoring tool.")]
	public uint diffractionMaxEdges; //Field offset: 0x38
	[Tooltip("(DEPRECATED) As of 2019.2, diffraction is enabled in the Sound Property Editor in the Authoring tool.")]
	public uint diffractionMaxPaths; //Field offset: 0x3C
	[Tooltip("(DEPRECATED) As of 2019.2, diffraction is enabled in the Sound Property Editor in the Authoring tool.")]
	public uint diffractionMaxPathLength; //Field offset: 0x40

	public AkSpatialAudioEmitter() { }

}

