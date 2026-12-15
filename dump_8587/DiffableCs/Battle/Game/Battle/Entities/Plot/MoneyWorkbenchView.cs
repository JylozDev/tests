namespace Game.Battle.Entities.Plot;

public class MoneyWorkbenchView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerParent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private List<UpgradeSlotContent`1<MoneyWorkbenchSpeedupUpgradeSlotDescription>> <SpeedupSlotsUpgradeContents>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private StateGroup _machinesStateGroup; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private PoopPileNodeView <PoopPileNodeView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private CashLootNodeView <_cashLootNodeView>k__BackingField; //Field offset: 0x50

	private CashLootNodeView _cashLootNodeView
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform MarkerParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PoopPileNodeView PoopPileNodeView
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

	public private List<UpgradeSlotContent`1<MoneyWorkbenchSpeedupUpgradeSlotDescription>> SpeedupSlotsUpgradeContents
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MoneyWorkbenchView() { }

	[CompilerGenerated]
	private CashLootNodeView get__cashLootNodeView() { }

	[CompilerGenerated]
	public Transform get_MarkerParent() { }

	[CompilerGenerated]
	public PoopPileNodeView get_PoopPileNodeView() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	[CompilerGenerated]
	public List<UpgradeSlotContent`1<MoneyWorkbenchSpeedupUpgradeSlotDescription>> get_SpeedupSlotsUpgradeContents() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set__cashLootNodeView(CashLootNodeView value) { }

	[CompilerGenerated]
	private void set_MarkerParent(Transform value) { }

	[CompilerGenerated]
	private void set_PoopPileNodeView(PoopPileNodeView value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(GameObject value) { }

	[CompilerGenerated]
	private void set_SpeedupSlotsUpgradeContents(List<UpgradeSlotContent`1<MoneyWorkbenchSpeedupUpgradeSlotDescription>> value) { }

	[CompilerGenerated]
	public void set_TargetObjectView(TargetObjectView value) { }

	public void SetCashPileStateByAmount(int amount) { }

	public void SetWorkbenchMachinesState(bool active) { }

}

