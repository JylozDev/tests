namespace Game.Battle.EntityModel.VehicleBench;

public class VehicleBenchDialogView : MonoBehaviour
{
	internal enum VehicleItemType : int
	{
		Unavailable = 0,
		Empty = 1,
		Available = 2,
		NotGarage = 3,
		None = 4,
	}

	[CompilerGenerated]
	[SerializeField]
	private InventoryDialogHeaderView <Header>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Int32> <CountBusy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private VehicleBenchItemView[] <VehicleBenchItems>k__BackingField; //Field offset: 0x30

	public private TextLabel<Int32, Int32> CountBusy
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryDialogHeaderView Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private VehicleBenchItemView[] VehicleBenchItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public VehicleBenchDialogView() { }

	public void ActivateVehicleItem(int amount) { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32> get_CountBusy() { }

	[CompilerGenerated]
	public InventoryDialogHeaderView get_Header() { }

	[CompilerGenerated]
	public VehicleBenchItemView[] get_VehicleBenchItems() { }

	[CompilerGenerated]
	private void set_CountBusy(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_Header(InventoryDialogHeaderView value) { }

	[CompilerGenerated]
	private void set_VehicleBenchItems(VehicleBenchItemView[] value) { }

	public void SetGlow(int index, bool isActive) { }

	public void SetItemState(int index, VehicleItemType state) { }

}

