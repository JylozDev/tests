namespace Game.Battle;

[CreateAssetMenu(fileName = "LootViewDescriptions", menuName = "ScriptableObjects/ViewDescription/LootViewDescriptions")]
public class LootViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReference _lootEntityView; //Field offset: 0x18
	[CompilerGenerated]
	private LoadedComponentContent<LootEntityView> <LootEntityView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private long <TriggerMarkerTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <BagDropEvent>k__BackingField; //Field offset: 0x30

	public private Event BagDropEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<LootEntityView> LootEntityView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private long TriggerMarkerTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public LootViewDescriptions() { }

	[CompilerGenerated]
	public Event get_BagDropEvent() { }

	[CompilerGenerated]
	public LoadedComponentContent<LootEntityView> get_LootEntityView() { }

	[CompilerGenerated]
	public long get_TriggerMarkerTime() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_BagDropEvent(Event value) { }

	[CompilerGenerated]
	private void set_LootEntityView(LoadedComponentContent<LootEntityView> value) { }

	[CompilerGenerated]
	private void set_TriggerMarkerTime(long value) { }

}

