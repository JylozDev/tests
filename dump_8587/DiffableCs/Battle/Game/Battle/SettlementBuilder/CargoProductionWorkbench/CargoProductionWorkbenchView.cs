namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench;

public class CargoProductionWorkbenchView : MonoBehaviour, IRoomCulledView
{
	[CompilerGenerated]
	[SerializeField]
	private Collider <TargetCollider>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private UpgradeSlotContent<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>[] <SlotsUpgradeContents>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Transform <TimerParent>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private CargoSlotView[] <CargoSlotViews>k__BackingField; //Field offset: 0x50

	public CargoSlotView[] CargoSlotViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Transform MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public UpgradeSlotContent<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>[] SlotsUpgradeContents
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public GameObject SoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Collider TargetCollider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Transform TimerParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CargoProductionWorkbenchView() { }

	[CompilerGenerated]
	public CargoSlotView[] get_CargoSlotViews() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public UpgradeSlotContent<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>[] get_SlotsUpgradeContents() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	[CompilerGenerated]
	public Collider get_TargetCollider() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	public Transform get_TimerParent() { }

	private void OnDrawGizmos() { }

	[CompilerGenerated]
	public void set_CargoSlotViews(CargoSlotView[] value) { }

	[CompilerGenerated]
	public void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	public void set_SlotsUpgradeContents(UpgradeSlotContent<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>[] value) { }

	[CompilerGenerated]
	public void set_SoundEmitter(GameObject value) { }

	[CompilerGenerated]
	public void set_TargetCollider(Collider value) { }

	[CompilerGenerated]
	public void set_TargetObjectView(TargetObjectView value) { }

	[CompilerGenerated]
	public void set_TimerParent(Transform value) { }

	public override void SetRoomCulled(bool value) { }

}

