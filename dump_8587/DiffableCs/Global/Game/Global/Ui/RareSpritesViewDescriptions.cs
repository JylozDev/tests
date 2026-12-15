namespace Game.Global.UI;

[DefaultMember("Item")]
public class RareSpritesViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private RarityItems[] _rarityItems; //Field offset: 0x18
	private readonly Dictionary<RarityItem, RarityItems> _rarityItemsDict; //Field offset: 0x20

	public RarityItems Item
	{
		 get { } //Length: 81
	}

	public RareSpritesViewDescriptions() { }

	public RarityItems get_Item(RarityItem rareItem) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

