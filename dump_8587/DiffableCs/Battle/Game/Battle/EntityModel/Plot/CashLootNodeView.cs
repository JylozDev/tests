namespace Game.Battle.EntityModel.Plot;

public class CashLootNodeView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <CashViewStateGroup>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <MoneyWorkbenchCashPileSizeIntervals>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Event <TakeMoneyEvent>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Event <ArrestEvent>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("May be null")]
	private CashZone <CashZone>k__BackingField; //Field offset: 0x50

	public private Event ArrestEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StateGroup CashViewStateGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CashZone CashZone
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

	public private Int32[] MoneyWorkbenchCashPileSizeIntervals
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event TakeMoneyEvent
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

	public CashLootNodeView() { }

	[CompilerGenerated]
	public Event get_ArrestEvent() { }

	[CompilerGenerated]
	public StateGroup get_CashViewStateGroup() { }

	[CompilerGenerated]
	public CashZone get_CashZone() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public Int32[] get_MoneyWorkbenchCashPileSizeIntervals() { }

	[CompilerGenerated]
	public Event get_TakeMoneyEvent() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	private void OnValidate() { }

	[CompilerGenerated]
	private void set_ArrestEvent(Event value) { }

	[CompilerGenerated]
	private void set_CashViewStateGroup(StateGroup value) { }

	[CompilerGenerated]
	private void set_CashZone(CashZone value) { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_MoneyWorkbenchCashPileSizeIntervals(Int32[] value) { }

	[CompilerGenerated]
	private void set_TakeMoneyEvent(Event value) { }

	[CompilerGenerated]
	public void set_TargetObjectView(TargetObjectView value) { }

	public void SetCashAmount(int amount) { }

}

