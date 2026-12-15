namespace Game.Realm.Sectors;

public class RealmGridViewDescription : ISerializationCallbackReceiver
{
	[SerializeField]
	private int _realmVersion; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private AssetReference <Prefab>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private LoadedComponentContent<RealmGridView> <Content>k__BackingField; //Field offset: 0x20

	public private LoadedComponentContent<RealmGridView> Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private AssetReference Prefab
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmVersion RealmVersion
	{
		 get { } //Length: 95
	}

	public RealmGridViewDescription() { }

	[CompilerGenerated]
	public LoadedComponentContent<RealmGridView> get_Content() { }

	[CompilerGenerated]
	private AssetReference get_Prefab() { }

	public RealmVersion get_RealmVersion() { }

	[CompilerGenerated]
	private void set_Content(LoadedComponentContent<RealmGridView> value) { }

	[CompilerGenerated]
	private void set_Prefab(AssetReference value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

