namespace Game.Global.SkinCenter.ViewDescriptions;

public class SkinCenterShopPacksViewDescriptions : ViewDescriptions<ShopPackDescription, SkinCenterShopPacksViewDescription>
{
	[CompilerGenerated]
	[Header("---Timer Settings---")]
	[SerializeField]
	private int <LastMinForAttentionTimer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Header("---Main Menu Widget---")]
	[SerializeField]
	private CarouselDurations <WidgetCarouselDurations>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private int <WidgetMaxPacks>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Header("---Localizations---")]
	[SerializeField]
	private ReadOnly<Money> <BuyShopPackButtonText>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <TimerIsOverButtonText>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <GoToPackButtonText>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SetPacksTimerTooltipTitle>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SetPacksTimerTooltipDescription>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Header("---Layouts and Sizes---")]
	[SerializeField]
	private Vector2 <ShopPackSquareSize>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <ShopPackRectangleSize>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private float <PackPreviewContentPadding>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private float <PackPreviewContentSpacing>k__BackingField; //Field offset: 0x7C
	[Header("---Pack Preview Cell Descriptions---")]
	[SerializeField]
	private List<CellDescriptionPair> _cellSizes; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <EmotionsCell>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <CarCell>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <HelicopterCell>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <WeaponCell>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <WeaponHandgunCell>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private CellDescription <CryptoCoinsCell>k__BackingField; //Field offset: 0xB0
	private readonly Dictionary<CharacterTabDescription, CellDescription> _characterCell; //Field offset: 0xB8
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> <CellSizes>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[Header("---Other Settings---")]
	[SerializeField]
	private Shader <MultiGradientShader>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private Material <RevealShineFxMat>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private RevealShineFxSettings <RevealShineFxSettings>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private Material <PreviewBackgroundBlurMat>k__BackingField; //Field offset: 0x110

	public private ReadOnly<Money> BuyShopPackButtonText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private CellDescription CarCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> CellSizes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CellDescription CryptoCoinsCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CellDescription EmotionsCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString GoToPackButtonText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CellDescription HelicopterCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private int LastMinForAttentionTimer
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Shader MultiGradientShader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float PackPreviewContentPadding
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float PackPreviewContentSpacing
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Material PreviewBackgroundBlurMat
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Material RevealShineFxMat
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RevealShineFxSettings RevealShineFxSettings
	{
		[CompilerGenerated]
		 get { } //Length: 49
		[CompilerGenerated]
		private set { } //Length: 59
	}

	public private LocalizedString SetPacksTimerTooltipDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString SetPacksTimerTooltipTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector2 ShopPackRectangleSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector2 ShopPackSquareSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private LocalizedString TimerIsOverButtonText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CellDescription WeaponCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CellDescription WeaponHandgunCell
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CarouselDurations WidgetCarouselDurations
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int WidgetMaxPacks
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SkinCenterShopPacksViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public ReadOnly<Money> get_BuyShopPackButtonText() { }

	[CompilerGenerated]
	public CellDescription get_CarCell() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> get_CellSizes() { }

	[CompilerGenerated]
	public CellDescription get_CryptoCoinsCell() { }

	[CompilerGenerated]
	public CellDescription get_EmotionsCell() { }

	[CompilerGenerated]
	public LocalizedString get_GoToPackButtonText() { }

	[CompilerGenerated]
	public CellDescription get_HelicopterCell() { }

	[CompilerGenerated]
	public int get_LastMinForAttentionTimer() { }

	[CompilerGenerated]
	public Shader get_MultiGradientShader() { }

	[CompilerGenerated]
	public float get_PackPreviewContentPadding() { }

	[CompilerGenerated]
	public float get_PackPreviewContentSpacing() { }

	[CompilerGenerated]
	public Material get_PreviewBackgroundBlurMat() { }

	[CompilerGenerated]
	public Material get_RevealShineFxMat() { }

	[CompilerGenerated]
	public RevealShineFxSettings get_RevealShineFxSettings() { }

	[CompilerGenerated]
	public LocalizedString get_SetPacksTimerTooltipDescription() { }

	[CompilerGenerated]
	public LocalizedString get_SetPacksTimerTooltipTitle() { }

	[CompilerGenerated]
	public Vector2 get_ShopPackRectangleSize() { }

	[CompilerGenerated]
	public Vector2 get_ShopPackSquareSize() { }

	[CompilerGenerated]
	public LocalizedString get_TimerIsOverButtonText() { }

	[CompilerGenerated]
	public CellDescription get_WeaponCell() { }

	[CompilerGenerated]
	public CellDescription get_WeaponHandgunCell() { }

	[CompilerGenerated]
	public CarouselDurations get_WidgetCarouselDurations() { }

	[CompilerGenerated]
	public int get_WidgetMaxPacks() { }

	[CompilerGenerated]
	private void set_BuyShopPackButtonText(ReadOnly<Money> value) { }

	[CompilerGenerated]
	private void set_CarCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_CellSizes(ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> value) { }

	[CompilerGenerated]
	private void set_CryptoCoinsCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_EmotionsCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_GoToPackButtonText(LocalizedString value) { }

	[CompilerGenerated]
	private void set_HelicopterCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_LastMinForAttentionTimer(int value) { }

	[CompilerGenerated]
	private void set_MultiGradientShader(Shader value) { }

	[CompilerGenerated]
	private void set_PackPreviewContentPadding(float value) { }

	[CompilerGenerated]
	private void set_PackPreviewContentSpacing(float value) { }

	[CompilerGenerated]
	private void set_PreviewBackgroundBlurMat(Material value) { }

	[CompilerGenerated]
	private void set_RevealShineFxMat(Material value) { }

	[CompilerGenerated]
	private void set_RevealShineFxSettings(RevealShineFxSettings value) { }

	[CompilerGenerated]
	private void set_SetPacksTimerTooltipDescription(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SetPacksTimerTooltipTitle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ShopPackRectangleSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_ShopPackSquareSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_TimerIsOverButtonText(LocalizedString value) { }

	[CompilerGenerated]
	private void set_WeaponCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_WeaponHandgunCell(CellDescription value) { }

	[CompilerGenerated]
	private void set_WidgetCarouselDurations(CarouselDurations value) { }

	[CompilerGenerated]
	private void set_WidgetMaxPacks(int value) { }

}

