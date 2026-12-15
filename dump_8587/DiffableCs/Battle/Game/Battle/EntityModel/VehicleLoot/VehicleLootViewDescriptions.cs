namespace Game.Battle.EntityModel.VehicleLoot;

[CreateAssetMenu(fileName = "VehicleLootViewDescriptions", menuName = "ScriptableObjects/ViewDescription/VehicleLootViewDescriptions")]
public class VehicleLootViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private long <TriggerMarkerTime>k__BackingField; //Field offset: 0x18
	[SerializeField]
	private AssetReference _prefab; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Title>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <VehicleLootDropSound>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private PooledLoadedComponentContent<VehicleLootView> <View>k__BackingField; //Field offset: 0x38

	public private LocalizedString Title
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

	public private Event VehicleLootDropSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<VehicleLootView> View
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public VehicleLootViewDescriptions() { }

	[CompilerGenerated]
	public LocalizedString get_Title() { }

	[CompilerGenerated]
	public long get_TriggerMarkerTime() { }

	[CompilerGenerated]
	public Event get_VehicleLootDropSound() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<VehicleLootView> get_View() { }

	[CompilerGenerated]
	private void set_Title(LocalizedString value) { }

	[CompilerGenerated]
	private void set_TriggerMarkerTime(long value) { }

	[CompilerGenerated]
	private void set_VehicleLootDropSound(Event value) { }

	[CompilerGenerated]
	private void set_View(PooledLoadedComponentContent<VehicleLootView> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

