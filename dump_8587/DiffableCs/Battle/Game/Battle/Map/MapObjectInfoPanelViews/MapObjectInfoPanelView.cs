namespace Game.Battle.Map.MapObjectInfoPanelViews;

public class MapObjectInfoPanelView : MonoBehaviour, ISerializationCallbackReceiver
{
	private class Activity
	{
		[SerializeField]
		public LocationActivity LocationActivity; //Field offset: 0x10
		[SerializeField]
		public GameObject GameObject; //Field offset: 0x18

		public Activity() { }

	}

	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <CloseButtonView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <RewardParent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private int <HorizontalCount>k__BackingField; //Field offset: 0x30
	[SerializeField]
	[Space]
	private LocalizeStringEvent _title; //Field offset: 0x38
	[SerializeField]
	private LocalizeStringEvent _desc; //Field offset: 0x40
	[SerializeField]
	public TextLabel<Int32> TradingBonusInfoText; //Field offset: 0x48
	[SerializeField]
	public TextLabel<Int32> SpeedBonusText; //Field offset: 0x50
	[SerializeField]
	public TextLabel<Money> CashBonusText; //Field offset: 0x58
	[SerializeField]
	private ClanInfoProtectorView _protectorInfo; //Field offset: 0x60
	[SerializeField]
	private GameObject _profitsInfo; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private MapObjectInfoOwnerView <OwnerInfo>k__BackingField; //Field offset: 0x70
	[SerializeField]
	private ScrollRect _scroll; //Field offset: 0x78
	[SerializeField]
	private Image _buildingIcon; //Field offset: 0x80
	[SerializeField]
	private List<Activity> _activities; //Field offset: 0x88
	[Header("Reward")]
	[SerializeField]
	private LayoutElement _rewardLayout; //Field offset: 0x90
	[SerializeField]
	private Vector2 _cellSize; //Field offset: 0x98
	[SerializeField]
	private ColorStyleViewDescription _colorStyle; //Field offset: 0xA0
	[SerializeField]
	private PaletteColor _activeMoveBaseButtonPaletteColor; //Field offset: 0xA8
	[SerializeField]
	private PaletteColor _inactiveMoveBaseButtonPaletteColor; //Field offset: 0xB0
	private string _activeMoveBaseButtonColorHtml; //Field offset: 0xB8
	private string _inactiveMoveBaseButtonColorHtml; //Field offset: 0xC0
	private TimeSpan _oldTime; //Field offset: 0xC8
	private readonly Dictionary<LocationActivity, GameObject> _activityDict; //Field offset: 0xD0
	private Nullable<Boolean> _hasError; //Field offset: 0xD8

	public private ClickButtonView CloseButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int HorizontalCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private MapObjectInfoOwnerView OwnerInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform RewardParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MapObjectInfoPanelView() { }

	public void ClearActivities() { }

	public void DiscardScrollPosition() { }

	[CompilerGenerated]
	public ClickButtonView get_CloseButtonView() { }

	[CompilerGenerated]
	public int get_HorizontalCount() { }

	[CompilerGenerated]
	public MapObjectInfoOwnerView get_OwnerInfo() { }

	[CompilerGenerated]
	public RectTransform get_RewardParent() { }

	[CompilerGenerated]
	private void set_CloseButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_HorizontalCount(int value) { }

	[CompilerGenerated]
	private void set_OwnerInfo(MapObjectInfoOwnerView value) { }

	[CompilerGenerated]
	private void set_RewardParent(RectTransform value) { }

	public void SetActivityActive(LocationActivity activity) { }

	public void SetBuildingProfitsVisible(bool isVisible) { }

	public void SetCellPosition(RectTransform cellItemView, int x, int y) { }

	public void SetHideProtectorBlock() { }

	public void SetIcon(Sprite sprite, Color color) { }

	public void SetInfo(LocalizedString title, LocalizedString desc) { }

	public void SetOwnerPlotActive(bool isActive) { }

	public void SetProtectorLoadingState() { }

	public void SetProtectorName(string defenderTag, string defenderName) { }

	public void SetRewardContainerSize(int width, int height) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

