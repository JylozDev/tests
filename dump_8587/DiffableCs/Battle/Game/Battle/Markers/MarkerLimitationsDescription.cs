namespace Game.Battle.Markers;

public class MarkerLimitationsDescription : ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _name; //Field offset: 0x10
	[CompilerGenerated]
	[FilterEnumField]
	[SerializeField]
	private Marker <Marker>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private int <MaxCount>k__BackingField; //Field offset: 0x1C

	public private Marker Marker
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int MaxCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MarkerLimitationsDescription() { }

	[CompilerGenerated]
	public Marker get_Marker() { }

	[CompilerGenerated]
	public int get_MaxCount() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Marker(Marker value) { }

	[CompilerGenerated]
	private void set_MaxCount(int value) { }

}

