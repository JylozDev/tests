namespace Game.Battle.EntityModel.CargoExchanger;

public class CargoExchangerView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <FirstLookMarkerRoot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Transform[] <CargoParents>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private CashLootNodeView <_cashLootNodeView>k__BackingField; //Field offset: 0x40

	private CashLootNodeView _cashLootNodeView
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform[] CargoParents
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform FirstLookMarkerRoot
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

	public TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CargoExchangerView() { }

	[CompilerGenerated]
	private CashLootNodeView get__cashLootNodeView() { }

	[CompilerGenerated]
	public Transform[] get_CargoParents() { }

	[CompilerGenerated]
	public Transform get_FirstLookMarkerRoot() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set__cashLootNodeView(CashLootNodeView value) { }

	[CompilerGenerated]
	private void set_CargoParents(Transform[] value) { }

	[CompilerGenerated]
	private void set_FirstLookMarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	public void set_TargetObjectView(TargetObjectView value) { }

	public void SetCashAmount(int amount) { }

}

