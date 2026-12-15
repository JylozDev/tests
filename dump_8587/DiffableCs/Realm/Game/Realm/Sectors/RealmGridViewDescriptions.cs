namespace Game.Realm.Sectors;

public class RealmGridViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private RealmGridViewDescription[] <Versions>k__BackingField; //Field offset: 0x18
	private Dictionary<RealmVersion, RealmGridViewDescription> _byRealmVersion; //Field offset: 0x20

	private RealmGridViewDescription[] Versions
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmGridViewDescriptions() { }

	public RealmGridViewDescription Get(RealmVersion realmVersion) { }

	[CompilerGenerated]
	private RealmGridViewDescription[] get_Versions() { }

	[CompilerGenerated]
	private void set_Versions(RealmGridViewDescription[] value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

