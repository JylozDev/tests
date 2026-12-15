namespace Game.Global.SkinCenter.View;

public class SkinCenterShopPacksView : MonoBehaviour
{
	private enum TimerVisibility : int
	{
		Shown = 0,
		Hidden = 1,
	}

	private const int _shopPacksState = 0; //Field offset: 0x0
	private const int _packPreviewState = 1; //Field offset: 0x0
	[Header("---Common---")]
	[SerializeField]
	private StateGroup _stateView; //Field offset: 0x20
	[SerializeField]
	private EnumStateElement<TimerVisibility> _timerVisibility; //Field offset: 0x28
	[CompilerGenerated]
	[Header("---Shop Packs---")]
	[SerializeField]
	private RectTransform <ShopPacksContainer>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <ShopPacksScrollRect>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Transform <ShopPacksContentContainer>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SelectedPackInfo>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private TextLabel<TimeSpan> <SelectedPackTimer>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ShopPackTimerState> <SelectedPackTimerState>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <HeaderSelectedPack>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <DescriptionSelectedPack>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private Image <Background>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private LoadingView <LoadingView>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <GetPackInfoButton>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[Header("---Preview Pack---")]
	[SerializeField]
	private RectTransform <PackPreviewContainer>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <PackPreviewScrollRect>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Transform <PackPreviewContentContainer>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private TextLabel<TimeSpan> <OpenedPackTimer>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ShopPackTimerState> <OpenedPackTimerState>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <HeaderOpenedPack>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <DescriptionOpenedPack>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private LocalizeStringEvent <HeaderSelectedItem>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <DescriptionSelectedItem>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<RarityItem> <RarityItem>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<SkinCenterCosmeticPlateState> <CosmeticPlate>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <CosmeticTooltipButton>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterGenderToggleSwitchView <GenderToggleSwitch>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterArrowsView <ArrowsView>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <BuyButton>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <BuyButtonTextLabel>k__BackingField; //Field offset: 0x100

	public private SkinCenterArrowsView ArrowsView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Image Background
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView BuyButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizeStringEvent BuyButtonTextLabel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<SkinCenterCosmeticPlateState> CosmeticPlate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PointerButtonView CosmeticTooltipButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizeStringEvent DescriptionOpenedPack
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizeStringEvent DescriptionSelectedItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizeStringEvent DescriptionSelectedPack
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterGenderToggleSwitchView GenderToggleSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CompositeButtonView GetPackInfoButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private LocalizeStringEvent HeaderOpenedPack
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizeStringEvent HeaderSelectedItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizeStringEvent HeaderSelectedPack
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadingView LoadingView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<TimeSpan> OpenedPackTimer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<ShopPackTimerState> OpenedPackTimerState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RectTransform PackPreviewContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform PackPreviewContentContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ScrollRect PackPreviewScrollRect
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<RarityItem> RarityItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GameObject SelectedPackInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<TimeSpan> SelectedPackTimer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ShopPackTimerState> SelectedPackTimerState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform ShopPacksContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform ShopPacksContentContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ScrollRect ShopPacksScrollRect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterShopPacksView() { }

	[CompilerGenerated]
	public SkinCenterArrowsView get_ArrowsView() { }

	[CompilerGenerated]
	public Image get_Background() { }

	[CompilerGenerated]
	public CompositeButtonView get_BuyButton() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_BuyButtonTextLabel() { }

	[CompilerGenerated]
	public EnumStateElement<SkinCenterCosmeticPlateState> get_CosmeticPlate() { }

	[CompilerGenerated]
	public PointerButtonView get_CosmeticTooltipButton() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_DescriptionOpenedPack() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_DescriptionSelectedItem() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_DescriptionSelectedPack() { }

	[CompilerGenerated]
	public SkinCenterGenderToggleSwitchView get_GenderToggleSwitch() { }

	[CompilerGenerated]
	public CompositeButtonView get_GetPackInfoButton() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_HeaderOpenedPack() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_HeaderSelectedItem() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_HeaderSelectedPack() { }

	[CompilerGenerated]
	public LoadingView get_LoadingView() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_OpenedPackTimer() { }

	[CompilerGenerated]
	public EnumStateElement<ShopPackTimerState> get_OpenedPackTimerState() { }

	[CompilerGenerated]
	public RectTransform get_PackPreviewContainer() { }

	[CompilerGenerated]
	public Transform get_PackPreviewContentContainer() { }

	[CompilerGenerated]
	public ScrollRect get_PackPreviewScrollRect() { }

	[CompilerGenerated]
	public EnumStateElement<RarityItem> get_RarityItem() { }

	[CompilerGenerated]
	public GameObject get_SelectedPackInfo() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_SelectedPackTimer() { }

	[CompilerGenerated]
	public EnumStateElement<ShopPackTimerState> get_SelectedPackTimerState() { }

	[CompilerGenerated]
	public RectTransform get_ShopPacksContainer() { }

	[CompilerGenerated]
	public Transform get_ShopPacksContentContainer() { }

	[CompilerGenerated]
	public ScrollRect get_ShopPacksScrollRect() { }

	public void HidePackTimer() { }

	[CompilerGenerated]
	private void set_ArrowsView(SkinCenterArrowsView value) { }

	[CompilerGenerated]
	private void set_Background(Image value) { }

	[CompilerGenerated]
	private void set_BuyButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_BuyButtonTextLabel(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_CosmeticPlate(EnumStateElement<SkinCenterCosmeticPlateState> value) { }

	[CompilerGenerated]
	private void set_CosmeticTooltipButton(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_DescriptionOpenedPack(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_DescriptionSelectedItem(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_DescriptionSelectedPack(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_GenderToggleSwitch(SkinCenterGenderToggleSwitchView value) { }

	[CompilerGenerated]
	private void set_GetPackInfoButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_HeaderOpenedPack(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_HeaderSelectedItem(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_HeaderSelectedPack(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_LoadingView(LoadingView value) { }

	[CompilerGenerated]
	private void set_OpenedPackTimer(TextLabel<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_OpenedPackTimerState(EnumStateElement<ShopPackTimerState> value) { }

	[CompilerGenerated]
	private void set_PackPreviewContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_PackPreviewContentContainer(Transform value) { }

	[CompilerGenerated]
	private void set_PackPreviewScrollRect(ScrollRect value) { }

	[CompilerGenerated]
	private void set_RarityItem(EnumStateElement<RarityItem> value) { }

	[CompilerGenerated]
	private void set_SelectedPackInfo(GameObject value) { }

	[CompilerGenerated]
	private void set_SelectedPackTimer(TextLabel<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_SelectedPackTimerState(EnumStateElement<ShopPackTimerState> value) { }

	[CompilerGenerated]
	private void set_ShopPacksContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_ShopPacksContentContainer(Transform value) { }

	[CompilerGenerated]
	private void set_ShopPacksScrollRect(ScrollRect value) { }

	public void ShowPackPreview() { }

	public void ShowPackTimer() { }

	public void ShowShopPacks() { }

}

