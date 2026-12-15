namespace Game.Battle.Markers.Markers3D;

public class Marker3DViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<Marker3DViewDescription> _markers; //Field offset: 0x18
	private readonly Dictionary<MapMarkerType, Marker3DViewDescription> _markersDictionary; //Field offset: 0x20
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<MapMarkerType, Marker3DViewDescription> <Markers>k__BackingField; //Field offset: 0x28

	public private ReadOnlyDictionaryNonAlloc<MapMarkerType, Marker3DViewDescription> Markers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Marker3DViewDescriptions() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<MapMarkerType, Marker3DViewDescription> get_Markers() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Markers(ReadOnlyDictionaryNonAlloc<MapMarkerType, Marker3DViewDescription> value) { }

}

