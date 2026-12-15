namespace Models.Models.VehicleTrunkInventories;

public class VehicleTrunkInventoriesModel : IEquatable<VehicleTrunkInventoriesModel>
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IInventoryModel <Inventory>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CargoInventoryModel <CargoInventoryModel>k__BackingField; //Field offset: 0x20

	public CargoInventoryModel CargoInventoryModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IInventoryModel Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public VehicleTrunkInventoriesModel(int Id, IInventoryModel Inventory, CargoInventoryModel CargoInventoryModel) { }

	[CompilerGenerated]
	protected VehicleTrunkInventoriesModel(VehicleTrunkInventoriesModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override VehicleTrunkInventoriesModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int Id, out IInventoryModel Inventory, out CargoInventoryModel CargoInventoryModel) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(VehicleTrunkInventoriesModel other) { }

	[CompilerGenerated]
	public CargoInventoryModel get_CargoInventoryModel() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IInventoryModel get_Inventory() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(VehicleTrunkInventoriesModel left, VehicleTrunkInventoriesModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(VehicleTrunkInventoriesModel left, VehicleTrunkInventoriesModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_CargoInventoryModel(CargoInventoryModel value) { }

	[CompilerGenerated]
	public void set_Id(int value) { }

	[CompilerGenerated]
	public void set_Inventory(IInventoryModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

