namespace Game.Global.Localization;

[DefaultMember("Item")]
public class LocaleIdentifiersLocalization : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private LocaleIdentifierLocalization[] _localizations; //Field offset: 0x18
	private readonly Dictionary<String, Text> _dictionary; //Field offset: 0x20

	public Text Item
	{
		 get { } //Length: 83
	}

	public LocaleIdentifiersLocalization() { }

	public Text get_Item(string identifier) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

