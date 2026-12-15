namespace Game.Battle.SettlementBuilder;

public class CargoOpenWorkbenchView : MonoBehaviour, IRoomCulledView
{
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private List<UpgradeSlotContent`1<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription>> <AdditionalSlotsUpgradeContents>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private List<UpgradeSlotContent`1<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> <SpeedupUpgradeContents>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Transform[] <Slots>k__BackingField; //Field offset: 0x40

	public private List<UpgradeSlotContent`1<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription>> AdditionalSlotsUpgradeContents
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

	public private Transform[] Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<UpgradeSlotContent`1<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> SpeedupUpgradeContents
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

	public CargoOpenWorkbenchView() { }

	[CompilerGenerated]
	public List<UpgradeSlotContent`1<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription>> get_AdditionalSlotsUpgradeContents() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public Transform[] get_Slots() { }

	[CompilerGenerated]
	public List<UpgradeSlotContent`1<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> get_SpeedupUpgradeContents() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	private void OnDrawGizmos() { }

	[CompilerGenerated]
	private void set_AdditionalSlotsUpgradeContents(List<UpgradeSlotContent`1<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription>> value) { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_Slots(Transform[] value) { }

	[CompilerGenerated]
	private void set_SpeedupUpgradeContents(List<UpgradeSlotContent`1<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	public override void SetRoomCulled(bool value) { }

}

