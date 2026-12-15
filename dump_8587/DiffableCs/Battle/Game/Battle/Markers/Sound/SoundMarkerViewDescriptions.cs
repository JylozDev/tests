namespace Game.Battle.Markers.Sound;

public class SoundMarkerViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<SoundMarkerDescription> _markerDescriptions; //Field offset: 0x18
	[SerializeField]
	private List<SoundMarkerRadiusDescription> _radiusDescriptions; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private float <MaxDistanceMinAlpha>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private float <FadeInTime>k__BackingField; //Field offset: 0x2C
	public Dictionary<Marker, SoundMarkerDescription> Values; //Field offset: 0x30
	public Dictionary<Radius, SoundMarkerRadiusDescription> Radiuses; //Field offset: 0x38

	public private float FadeInTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MaxDistanceMinAlpha
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public SoundMarkerViewDescriptions() { }

	[CompilerGenerated]
	public float get_FadeInTime() { }

	[CompilerGenerated]
	public float get_MaxDistanceMinAlpha() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_FadeInTime(float value) { }

	[CompilerGenerated]
	private void set_MaxDistanceMinAlpha(float value) { }

}

