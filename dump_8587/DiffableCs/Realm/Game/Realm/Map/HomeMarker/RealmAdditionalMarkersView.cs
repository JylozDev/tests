namespace Game.Realm.Map.HomeMarker;

public class RealmAdditionalMarkersView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private GameObject <TaxMarkerContainer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private GameObject <MembersContainer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private List<RealmMemberMarkerView> <MemberMarkers>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private GameObject <SmallSpacer>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private GameObject <BigSpacer>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private RectTransform _rectTransform; //Field offset: 0x48
	[SerializeField]
	private RectTransform _markersContainer; //Field offset: 0x50
	[SerializeField]
	private float _closeScale; //Field offset: 0x58
	[SerializeField]
	private float _farScale; //Field offset: 0x5C
	private float _lastZoom; //Field offset: 0x60

	public private GameObject BigSpacer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<RealmMemberMarkerView> MemberMarkers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject MembersContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject SmallSpacer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject TaxMarkerContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmAdditionalMarkersView() { }

	[CompilerGenerated]
	public GameObject get_BigSpacer() { }

	[CompilerGenerated]
	public List<RealmMemberMarkerView> get_MemberMarkers() { }

	[CompilerGenerated]
	public GameObject get_MembersContainer() { }

	[CompilerGenerated]
	public GameObject get_SmallSpacer() { }

	[CompilerGenerated]
	public GameObject get_TaxMarkerContainer() { }

	[CompilerGenerated]
	private void set_BigSpacer(GameObject value) { }

	[CompilerGenerated]
	private void set_MemberMarkers(List<RealmMemberMarkerView> value) { }

	[CompilerGenerated]
	private void set_MembersContainer(GameObject value) { }

	[CompilerGenerated]
	private void set_SmallSpacer(GameObject value) { }

	[CompilerGenerated]
	private void set_TaxMarkerContainer(GameObject value) { }

	public void SetPosition(Vector2 position) { }

	public void SetZoom(float value) { }

}

