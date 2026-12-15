namespace Game.Battle.Markers;

public class MarkerViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	private const int _toServerTime = 1000; //Field offset: 0x0
	[SerializeField]
	private List<MarkerViewDescription> _markers; //Field offset: 0x18
	[SerializeField]
	private List<MarkerLimitationsDescription> _markerLimitations; //Field offset: 0x20
	[CompilerGenerated]
	[Header("General Settings")]
	[SerializeField]
	[Space]
	private float <FadeTime>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private float _minShowTime; //Field offset: 0x2C
	[SerializeField]
	private float _lifeTime; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <KeyboardScale>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[SerializeField]
	private float <TouchScale>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <FirstLookMarkerRaycastLength>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[Header("Vertical Line Settings")]
	[SerializeField]
	[Space]
	private float <LineLength>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private float <LineDisableDistance>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[Header("Ping Settings")]
	[SerializeField]
	[Space]
	private long <PingMarkerDuration>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Event <PingMarkerSoundEvent>k__BackingField; //Field offset: 0x50
	private Dictionary<Marker, MarkerViewDescription> _markersDictionary; //Field offset: 0x58
	private Dictionary<Marker, MarkerLimitationsDescription> _markerLimitationsDictionary; //Field offset: 0x60
	private Dictionary<PingMarkTypeDescription, Marker> _pingMarkerByType; //Field offset: 0x68
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<Marker, MarkerViewDescription> <Markers>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<Marker, MarkerLimitationsDescription> <MarkersLimitations>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<PingMarkTypeDescription, Marker> <PingMarkerByType>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private long <MinShowTime>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private long <LifeTime>k__BackingField; //Field offset: 0x90

	public private float FadeTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float FirstLookMarkerRaycastLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float KeyboardScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private long LifeTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private float LineDisableDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float LineLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private ReadOnlyDictionaryNonAlloc<Marker, MarkerViewDescription> Markers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionaryNonAlloc<Marker, MarkerLimitationsDescription> MarkersLimitations
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private long MinShowTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private ReadOnlyDictionaryNonAlloc<PingMarkTypeDescription, Marker> PingMarkerByType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private long PingMarkerDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Event PingMarkerSoundEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float TouchScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public MarkerViewDescriptions() { }

	[CompilerGenerated]
	public float get_FadeTime() { }

	[CompilerGenerated]
	public float get_FirstLookMarkerRaycastLength() { }

	[CompilerGenerated]
	public float get_KeyboardScale() { }

	[CompilerGenerated]
	public long get_LifeTime() { }

	[CompilerGenerated]
	public float get_LineDisableDistance() { }

	[CompilerGenerated]
	public float get_LineLength() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<Marker, MarkerViewDescription> get_Markers() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<Marker, MarkerLimitationsDescription> get_MarkersLimitations() { }

	[CompilerGenerated]
	public long get_MinShowTime() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<PingMarkTypeDescription, Marker> get_PingMarkerByType() { }

	[CompilerGenerated]
	public long get_PingMarkerDuration() { }

	[CompilerGenerated]
	public Event get_PingMarkerSoundEvent() { }

	[CompilerGenerated]
	public float get_TouchScale() { }

	[CompilerGenerated]
	private void set_FadeTime(float value) { }

	[CompilerGenerated]
	private void set_FirstLookMarkerRaycastLength(float value) { }

	[CompilerGenerated]
	private void set_KeyboardScale(float value) { }

	[CompilerGenerated]
	private void set_LifeTime(long value) { }

	[CompilerGenerated]
	private void set_LineDisableDistance(float value) { }

	[CompilerGenerated]
	private void set_LineLength(float value) { }

	[CompilerGenerated]
	private void set_Markers(ReadOnlyDictionaryNonAlloc<Marker, MarkerViewDescription> value) { }

	[CompilerGenerated]
	private void set_MarkersLimitations(ReadOnlyDictionaryNonAlloc<Marker, MarkerLimitationsDescription> value) { }

	[CompilerGenerated]
	private void set_MinShowTime(long value) { }

	[CompilerGenerated]
	private void set_PingMarkerByType(ReadOnlyDictionaryNonAlloc<PingMarkTypeDescription, Marker> value) { }

	[CompilerGenerated]
	private void set_PingMarkerDuration(long value) { }

	[CompilerGenerated]
	private void set_PingMarkerSoundEvent(Event value) { }

	[CompilerGenerated]
	private void set_TouchScale(float value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

