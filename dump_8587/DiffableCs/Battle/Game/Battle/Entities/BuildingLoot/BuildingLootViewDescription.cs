namespace Game.Battle.Entities.BuildingLoot;

[CreateAssetMenu(fileName = "BuildingLootViewDescription", menuName = "ScriptableObjects/ViewDescription/BuildingLootViewDescription")]
public class BuildingLootViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private float _markersSwitchDistance; //Field offset: 0x18
	[SerializeField]
	private AssetReference _lootView; //Field offset: 0x20
	[CompilerGenerated]
	private float <MarkersSwitchDistanceSqr>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private LoadedComponentContent<BuildingLootView> <LootView>k__BackingField; //Field offset: 0x30

	public private LoadedComponentContent<BuildingLootView> LootView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float MarkersSwitchDistanceSqr
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public BuildingLootViewDescription() { }

	[CompilerGenerated]
	public LoadedComponentContent<BuildingLootView> get_LootView() { }

	[CompilerGenerated]
	public float get_MarkersSwitchDistanceSqr() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_LootView(LoadedComponentContent<BuildingLootView> value) { }

	[CompilerGenerated]
	private void set_MarkersSwitchDistanceSqr(float value) { }

}

