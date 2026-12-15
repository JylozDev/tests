namespace Game.Realm.Map.HomeMarker;

public class RealmMemberMarkerView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <RectTransform>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private GameObject _gameObject; //Field offset: 0x28
	[SerializeField]
	private GraphicsPalette _imagePalette; //Field offset: 0x30
	[SerializeField]
	private Image _image; //Field offset: 0x38
	[SerializeField]
	private ColorPartyViewDescription _colorPartyViewDescription; //Field offset: 0x40
	private Nullable<Boolean> _isActive; //Field offset: 0x48

	public private RectTransform RectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmMemberMarkerView() { }

	[CompilerGenerated]
	public RectTransform get_RectTransform() { }

	[CompilerGenerated]
	private void set_RectTransform(RectTransform value) { }

	public void SetActive(bool value) { }

	public void SetPartyColor(int partyIndex) { }

	public void SetSelfColor() { }

}

