namespace Game.Battle.SettlementBuilder;

public class CargoExchangeWorkbenchView : MonoBehaviour, IRoomCulledView
{
	internal struct CargoExchangeWorkbenchCargoSlotContent
	{
		[CompilerGenerated]
		[SerializeField]
		private EnumStateElement<PlotUpgradeContentState> <State>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[SerializeField]
		private Transform <CargoParent>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		[SerializeField]
		private Transform <Timer>k__BackingField; //Field offset: 0x10

		public private Transform CargoParent
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private EnumStateElement<PlotUpgradeContentState> State
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public private Transform Timer
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		[CompilerGenerated]
		[IsReadOnly]
		public Transform get_CargoParent() { }

		[CompilerGenerated]
		[IsReadOnly]
		public EnumStateElement<PlotUpgradeContentState> get_State() { }

		[CompilerGenerated]
		[IsReadOnly]
		public Transform get_Timer() { }

		[CompilerGenerated]
		private void set_CargoParent(Transform value) { }

		[CompilerGenerated]
		private void set_State(EnumStateElement<PlotUpgradeContentState> value) { }

		[CompilerGenerated]
		private void set_Timer(Transform value) { }

	}

	internal struct CargoExchangeWorkbenchSlotsContent
	{
		[CompilerGenerated]
		[SerializeField]
		private List<CargoExchangeWorkbenchCargoSlotContent> <CargoSlots>k__BackingField; //Field offset: 0x0

		public private List<CargoExchangeWorkbenchCargoSlotContent> CargoSlots
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 8
		}

		[CompilerGenerated]
		[IsReadOnly]
		public List<CargoExchangeWorkbenchCargoSlotContent> get_CargoSlots() { }

		[CompilerGenerated]
		private void set_CargoSlots(List<CargoExchangeWorkbenchCargoSlotContent> value) { }

	}

	internal struct CargoExchangeWorkbenchSpeedupToolContent
	{
		[CompilerGenerated]
		[SerializeField]
		private EnumStateElement<PlotUpgradeContentState> <State>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[SerializeField]
		private Transform <VfxRoot>k__BackingField; //Field offset: 0x8

		public private EnumStateElement<PlotUpgradeContentState> State
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public private Transform VfxRoot
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		[CompilerGenerated]
		[IsReadOnly]
		public EnumStateElement<PlotUpgradeContentState> get_State() { }

		[CompilerGenerated]
		[IsReadOnly]
		public Transform get_VfxRoot() { }

		[CompilerGenerated]
		private void set_State(EnumStateElement<PlotUpgradeContentState> value) { }

		[CompilerGenerated]
		private void set_VfxRoot(Transform value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <MainSlotCargoParent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Transform <MainSlotTimer>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private List<CargoExchangeWorkbenchSlotsContent> <AdditionalSlotUpgradeContents>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private List<CargoExchangeWorkbenchSpeedupToolContent> <SpeedupUpgradeContents>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x50

	public private List<CargoExchangeWorkbenchSlotsContent> AdditionalSlotUpgradeContents
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform MainSlotCargoParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform MainSlotTimer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject SoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<CargoExchangeWorkbenchSpeedupToolContent> SpeedupUpgradeContents
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoExchangeWorkbenchView() { }

	[CompilerGenerated]
	public List<CargoExchangeWorkbenchSlotsContent> get_AdditionalSlotUpgradeContents() { }

	[CompilerGenerated]
	public Transform get_MainSlotCargoParent() { }

	[CompilerGenerated]
	public Transform get_MainSlotTimer() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	[CompilerGenerated]
	public List<CargoExchangeWorkbenchSpeedupToolContent> get_SpeedupUpgradeContents() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_AdditionalSlotUpgradeContents(List<CargoExchangeWorkbenchSlotsContent> value) { }

	[CompilerGenerated]
	private void set_MainSlotCargoParent(Transform value) { }

	[CompilerGenerated]
	private void set_MainSlotTimer(Transform value) { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(GameObject value) { }

	[CompilerGenerated]
	private void set_SpeedupUpgradeContents(List<CargoExchangeWorkbenchSpeedupToolContent> value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	public override void SetRoomCulled(bool value) { }

}

