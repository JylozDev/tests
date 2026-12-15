namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchView : MonoBehaviour, IRoomCulledView
{
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Transform[] <Slots>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private List<UpgradeSlotContent`1<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> <SlotsUpgradeContents>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private TweenGroup <DoorAnimation>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <WorkingState>k__BackingField; //Field offset: 0x48

	public private TweenGroup DoorAnimation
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

	public private List<UpgradeSlotContent`1<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> SlotsUpgradeContents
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

	public private StateGroup WorkingState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoChargeWorkbenchView() { }

	[CompilerGenerated]
	public TweenGroup get_DoorAnimation() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public Transform[] get_Slots() { }

	[CompilerGenerated]
	public List<UpgradeSlotContent`1<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> get_SlotsUpgradeContents() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	public StateGroup get_WorkingState() { }

	private void OnDrawGizmos() { }

	[CompilerGenerated]
	private void set_DoorAnimation(TweenGroup value) { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_Slots(Transform[] value) { }

	[CompilerGenerated]
	private void set_SlotsUpgradeContents(List<UpgradeSlotContent`1<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	[CompilerGenerated]
	private void set_WorkingState(StateGroup value) { }

	public override void SetRoomCulled(bool value) { }

}

