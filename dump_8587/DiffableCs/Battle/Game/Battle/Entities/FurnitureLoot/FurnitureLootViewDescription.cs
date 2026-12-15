namespace Game.Battle.Entities.FurnitureLoot;

[CreateAssetMenu(fileName = "FurnitureLootViewDescription", menuName = "ScriptableObjects/ViewDescription/FurnitureLootViewDescription")]
public class FurnitureLootViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private float <MarkersSwitchDistance>k__BackingField; //Field offset: 0x18
	[SerializeField]
	private AssetReference _lootView; //Field offset: 0x20
	[CompilerGenerated]
	private LoadedComponentContent<FurnitureLootView> <LootView>k__BackingField; //Field offset: 0x28

	public private LoadedComponentContent<FurnitureLootView> LootView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float MarkersSwitchDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public FurnitureLootViewDescription() { }

	[CompilerGenerated]
	public LoadedComponentContent<FurnitureLootView> get_LootView() { }

	[CompilerGenerated]
	public float get_MarkersSwitchDistance() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_LootView(LoadedComponentContent<FurnitureLootView> value) { }

	[CompilerGenerated]
	private void set_MarkersSwitchDistance(float value) { }

}

