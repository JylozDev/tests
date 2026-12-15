namespace Game.Realm.Map.HomeMarker;

public class RealmHomeMarkerView : RealmMarkerView
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <CompositeButtonView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <HomeMarkersContainer>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private List<RealmMemberMarkerView> <HomeMarkers>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private RealmMarkerSelectionView <SelectionView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private RealmMarkerAttentionView <AttentionView>k__BackingField; //Field offset: 0x68
	[SerializeField]
	protected RectTransform _arrowTransform; //Field offset: 0x70
	private float _lastAngle; //Field offset: 0x78

	public private RealmMarkerAttentionView AttentionView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView CompositeButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<RealmMemberMarkerView> HomeMarkers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform HomeMarkersContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RealmMarkerSelectionView SelectionView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmHomeMarkerView() { }

	[CompilerGenerated]
	public RealmMarkerAttentionView get_AttentionView() { }

	[CompilerGenerated]
	public CompositeButtonView get_CompositeButtonView() { }

	[CompilerGenerated]
	public List<RealmMemberMarkerView> get_HomeMarkers() { }

	[CompilerGenerated]
	public RectTransform get_HomeMarkersContainer() { }

	[CompilerGenerated]
	public RealmMarkerSelectionView get_SelectionView() { }

	[CompilerGenerated]
	private void set_AttentionView(RealmMarkerAttentionView value) { }

	[CompilerGenerated]
	private void set_CompositeButtonView(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_HomeMarkers(List<RealmMemberMarkerView> value) { }

	[CompilerGenerated]
	private void set_HomeMarkersContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_SelectionView(RealmMarkerSelectionView value) { }

	public void SetArrowRotation(float angle) { }

	public void SetHomeMarkersRotation(float angle) { }

}

