namespace Game.Battle.Map.MapObjectInfoPanelViews;

public class MapObjectInfoOwnerView : MonoBehaviour
{
	internal enum HasOwner : int
	{
		None = 0,
		Player = 1,
	}

	[SerializeField]
	private TMP_Text _value; //Field offset: 0x20
	[SerializeField]
	private EnumStateElement<HasOwner> _hasOwnerState; //Field offset: 0x28
	[SerializeField]
	private Text<String, String> _owner; //Field offset: 0x30
	[SerializeField]
	private Text _noOwner; //Field offset: 0x38
	[SerializeField]
	private Text _unknownOwner; //Field offset: 0x40

	public MapObjectInfoOwnerView() { }

	public void SetNoOwner() { }

	public void SetOwner(string ownerTag, string ownerName) { }

	public void SetUnknownOwner() { }

}

