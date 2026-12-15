namespace Game.Battle.Laptop;

public class LaptopViewDescriptions : ViewDescriptions<TierDescription, LaptopViewDescription>
{
	[DefaultMember("Item")]
	internal struct Filter
	{
		[CompilerGenerated]
		[SerializeField]
		private LocalizedString <Title>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[SerializeField]
		private SubFilter[] <SubFilters>k__BackingField; //Field offset: 0x8

		public SubFilter Item
		{
			 get { } //Length: 50
		}

		public private SubFilter[] SubFilters
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private LocalizedString Title
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public SubFilter get_Item(int index) { }

		[CompilerGenerated]
		[IsReadOnly]
		public SubFilter[] get_SubFilters() { }

		[CompilerGenerated]
		[IsReadOnly]
		public LocalizedString get_Title() { }

		[CompilerGenerated]
		private void set_SubFilters(SubFilter[] value) { }

		[CompilerGenerated]
		private void set_Title(LocalizedString value) { }

	}

	internal struct SubFilter
	{
		[CompilerGenerated]
		[SerializeField]
		private Sprite <Icon>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[SerializeField]
		private BonusType <BonusType>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		[SerializeField]
		private InventoryItemTypeViewDescription[] <Types>k__BackingField; //Field offset: 0x10

		public private BonusType BonusType
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private Sprite Icon
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public private InventoryItemTypeViewDescription[] Types
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		[CompilerGenerated]
		[IsReadOnly]
		public BonusType get_BonusType() { }

		[CompilerGenerated]
		[IsReadOnly]
		public Sprite get_Icon() { }

		[CompilerGenerated]
		[IsReadOnly]
		public InventoryItemTypeViewDescription[] get_Types() { }

		[CompilerGenerated]
		private void set_BonusType(BonusType value) { }

		[CompilerGenerated]
		private void set_Icon(Sprite value) { }

		[CompilerGenerated]
		private void set_Types(InventoryItemTypeViewDescription[] value) { }

	}

	internal class UnlockCardIconDescription
	{
		[CompilerGenerated]
		[SerializeField]
		private Vector2 <ImageSizeDelta>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private Vector2 <ImagePivot>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[SerializeField]
		private Vector2 <ImageAnchoredPosition>k__BackingField; //Field offset: 0x20

		public private Vector2 ImageAnchoredPosition
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public private Vector2 ImagePivot
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public private Vector2 ImageSizeDelta
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public UnlockCardIconDescription() { }

		[CompilerGenerated]
		public Vector2 get_ImageAnchoredPosition() { }

		[CompilerGenerated]
		public Vector2 get_ImagePivot() { }

		[CompilerGenerated]
		public Vector2 get_ImageSizeDelta() { }

		[CompilerGenerated]
		private void set_ImageAnchoredPosition(Vector2 value) { }

		[CompilerGenerated]
		private void set_ImagePivot(Vector2 value) { }

		[CompilerGenerated]
		private void set_ImageSizeDelta(Vector2 value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ItemWithOutTierTitle>k__BackingField; //Field offset: 0x28
	[SerializeField]
	public Filter[] Filters; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <DirtyCashCountUpdateInterval>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Money> <UnlockCardDescription>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Money> <UnlockCardButton>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private UnlockCardIconDescription <UnlockCardIcon>k__BackingField; //Field offset: 0x50

	public private float DirtyCashCountUpdateInterval
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private LocalizedString ItemWithOutTierTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnly<Money> UnlockCardButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private ReadOnly<Money> UnlockCardDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private UnlockCardIconDescription UnlockCardIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LaptopViewDescriptions() { }

	[CompilerGenerated]
	public float get_DirtyCashCountUpdateInterval() { }

	[CompilerGenerated]
	public LocalizedString get_ItemWithOutTierTitle() { }

	[CompilerGenerated]
	public ReadOnly<Money> get_UnlockCardButton() { }

	[CompilerGenerated]
	public ReadOnly<Money> get_UnlockCardDescription() { }

	[CompilerGenerated]
	public UnlockCardIconDescription get_UnlockCardIcon() { }

	[CompilerGenerated]
	private void set_DirtyCashCountUpdateInterval(float value) { }

	[CompilerGenerated]
	private void set_ItemWithOutTierTitle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_UnlockCardButton(ReadOnly<Money> value) { }

	[CompilerGenerated]
	private void set_UnlockCardDescription(ReadOnly<Money> value) { }

	[CompilerGenerated]
	private void set_UnlockCardIcon(UnlockCardIconDescription value) { }

}

