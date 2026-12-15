namespace Game.Global.UI.SkinCenter;

public class SkinCenterItemView : MonoBehaviour, IComponentContent, IPointerEnterHandler, IEventSystemHandler
{
	[CompilerGenerated]
	[SerializeField]
	private ImageView <Image>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ImageExtend <NativeImage>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private GameObject <Confirmed>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<CellLockedType> <LockedState>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<RarityItem> <Rare>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <Index>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Name>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Button <Button>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Animator <ButtonAnimation>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private GameObject <ItemParts>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Int32> <ItemPartsText>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <CoinsCountText>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterContainerView <LoadingIndicator>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private NewContentIndicatorView <NewContentIndicatorView>k__BackingField; //Field offset: 0x88
	private Nullable<Boolean> _selected; //Field offset: 0x90
	private Nullable<Boolean> _confirmed; //Field offset: 0x92
	private Nullable<Int32> _lastIndex; //Field offset: 0x94
	private Nullable<Boolean> _hasName; //Field offset: 0x9C
	private Nullable<Boolean> _hasCoinsCount; //Field offset: 0x9E
	private Nullable<Boolean> _isActive; //Field offset: 0xA0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"owned", "max"})]
	private ValueTuple<Nullable`1<Int32>, Nullable`1<Int32>> _itemParts; //Field offset: 0xA4
	private CharacterSexDescription _sexData; //Field offset: 0xB8
	private Nullable<Int32> _wasNewlyUnlockedCount; //Field offset: 0xC0
	[CompilerGenerated]
	private ISkinCenterItemContext <ItemContext>k__BackingField; //Field offset: 0xC8

	private Button Button
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private Animator ButtonAnimation
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private TextMeshProUGUI CoinsCountText
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private GameObject Confirmed
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private ImageView Image
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private TextMeshProUGUI Index
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ISkinCenterItemContext ItemContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private GameObject ItemParts
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private TextLabel<Int32, Int32> ItemPartsText
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterContainerView LoadingIndicator
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	private EnumStateElement<CellLockedType> LockedState
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private LocalizeStringEvent Name
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private ImageExtend NativeImage
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private NewContentIndicatorView NewContentIndicatorView
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private EnumStateElement<RarityItem> Rare
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterItemView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	[CompilerGenerated]
	private Button get_Button() { }

	[CompilerGenerated]
	private Animator get_ButtonAnimation() { }

	[CompilerGenerated]
	private TextMeshProUGUI get_CoinsCountText() { }

	[CompilerGenerated]
	private GameObject get_Confirmed() { }

	[CompilerGenerated]
	private ImageView get_Image() { }

	[CompilerGenerated]
	private TextMeshProUGUI get_Index() { }

	[CompilerGenerated]
	public ISkinCenterItemContext get_ItemContext() { }

	[CompilerGenerated]
	private GameObject get_ItemParts() { }

	[CompilerGenerated]
	private TextLabel<Int32, Int32> get_ItemPartsText() { }

	[CompilerGenerated]
	public SkinCenterContainerView get_LoadingIndicator() { }

	[CompilerGenerated]
	private EnumStateElement<CellLockedType> get_LockedState() { }

	[CompilerGenerated]
	private LocalizeStringEvent get_Name() { }

	[CompilerGenerated]
	private ImageExtend get_NativeImage() { }

	[CompilerGenerated]
	private NewContentIndicatorView get_NewContentIndicatorView() { }

	[CompilerGenerated]
	private EnumStateElement<RarityItem> get_Rare() { }

	private void HideNumbers() { }

	private void OnButtonClicked() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void ResolveIndicator(ISkinCenterItemContext itemContext) { }

	[CompilerGenerated]
	private void set_Button(Button value) { }

	[CompilerGenerated]
	private void set_ButtonAnimation(Animator value) { }

	[CompilerGenerated]
	private void set_CoinsCountText(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_Confirmed(GameObject value) { }

	[CompilerGenerated]
	private void set_Image(ImageView value) { }

	[CompilerGenerated]
	private void set_Index(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_ItemContext(ISkinCenterItemContext value) { }

	[CompilerGenerated]
	private void set_ItemParts(GameObject value) { }

	[CompilerGenerated]
	private void set_ItemPartsText(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_LoadingIndicator(SkinCenterContainerView value) { }

	[CompilerGenerated]
	private void set_LockedState(EnumStateElement<CellLockedType> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_NativeImage(ImageExtend value) { }

	[CompilerGenerated]
	private void set_NewContentIndicatorView(NewContentIndicatorView value) { }

	[CompilerGenerated]
	private void set_Rare(EnumStateElement<RarityItem> value) { }

	private void SetActive(bool value) { }

	private void SetConfirmed(bool value) { }

	private void SetIcon(ISkinCenterItemContext itemContext, CharacterSexDescription sexData, out bool hasEmptyIcon) { }

	private void SetIndex(int index) { }

	public void SetModel(ISkinCenterItemContext itemContext, CharacterSexDescription sexData) { }

	private void SetSelected(bool value) { }

	private void ShowCoinsCount(ISkinCenterItemContext itemContext) { }

	private void ShowName(LocalizedString itemName) { }

	private void ShowNumbers(int ownedCount, int maxCount) { }

	private override void UnityEngine.EventSystems.IPointerEnterHandler.OnPointerEnter(PointerEventData eventData) { }

	private void Update() { }

}

