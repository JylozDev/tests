namespace Game.Battle.Entities.Building;

public class CopEquipmentCardView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Title>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemView <PrimaryWeapon>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemView <SecondaryWeapon>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemView <Vest>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemView[] <QuickSlots>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemView <Car>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private InventoryItemView <Helicopter>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[EnumInfo(typeof(CopEquipCardStatus))]
	[SerializeField]
	private EnumStateElement<CopEquipCardStatus> <CardState>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Image <BadgeIcon>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Int32, Boolean> <BadgesAmountLabel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <BadgesButton>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[EnumInfo(typeof(CopEquipTimerState))]
	[SerializeField]
	private EnumStateElement<CopEquipTimerState> <TimerState>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan> <Timer>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <TimerTooltipButton>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <EquipButton>k__BackingField; //Field offset: 0x90

	public private Image BadgeIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32, Int32, Boolean> BadgesAmountLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PointerButtonView BadgesButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryItemView Car
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<CopEquipCardStatus> CardState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView EquipButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private InventoryItemView Helicopter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryItemView PrimaryWeapon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryItemView[] QuickSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryItemView SecondaryWeapon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<TimeSpan> Timer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private EnumStateElement<CopEquipTimerState> TimerState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PointerButtonView TimerTooltipButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizeStringEvent Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryItemView Vest
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CopEquipmentCardView() { }

	[CompilerGenerated]
	public Image get_BadgeIcon() { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32, Boolean> get_BadgesAmountLabel() { }

	[CompilerGenerated]
	public PointerButtonView get_BadgesButton() { }

	[CompilerGenerated]
	public InventoryItemView get_Car() { }

	[CompilerGenerated]
	public EnumStateElement<CopEquipCardStatus> get_CardState() { }

	[CompilerGenerated]
	public CompositeButtonView get_EquipButton() { }

	[CompilerGenerated]
	public InventoryItemView get_Helicopter() { }

	[CompilerGenerated]
	public InventoryItemView get_PrimaryWeapon() { }

	[CompilerGenerated]
	public InventoryItemView[] get_QuickSlots() { }

	[CompilerGenerated]
	public InventoryItemView get_SecondaryWeapon() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_Timer() { }

	[CompilerGenerated]
	public EnumStateElement<CopEquipTimerState> get_TimerState() { }

	[CompilerGenerated]
	public PointerButtonView get_TimerTooltipButton() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_Title() { }

	[CompilerGenerated]
	public InventoryItemView get_Vest() { }

	[CompilerGenerated]
	private void set_BadgeIcon(Image value) { }

	[CompilerGenerated]
	private void set_BadgesAmountLabel(TextLabel<Int32, Int32, Boolean> value) { }

	[CompilerGenerated]
	private void set_BadgesButton(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_Car(InventoryItemView value) { }

	[CompilerGenerated]
	private void set_CardState(EnumStateElement<CopEquipCardStatus> value) { }

	[CompilerGenerated]
	private void set_EquipButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Helicopter(InventoryItemView value) { }

	[CompilerGenerated]
	private void set_PrimaryWeapon(InventoryItemView value) { }

	[CompilerGenerated]
	private void set_QuickSlots(InventoryItemView[] value) { }

	[CompilerGenerated]
	private void set_SecondaryWeapon(InventoryItemView value) { }

	[CompilerGenerated]
	private void set_Timer(TextLabel<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_TimerState(EnumStateElement<CopEquipTimerState> value) { }

	[CompilerGenerated]
	private void set_TimerTooltipButton(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_Title(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_Vest(InventoryItemView value) { }

}

