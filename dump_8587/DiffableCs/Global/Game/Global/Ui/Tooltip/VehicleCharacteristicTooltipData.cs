namespace Game.Global.UI.Tooltip;

public abstract class VehicleCharacteristicTooltipData : IEquatable<VehicleCharacteristicTooltipData>
{
	[Nullable(0)]
	[NullableContext(1)]
	internal class Horizontal : VehicleCharacteristicTooltipData, IEquatable<Horizontal>
	{
		[CompilerGenerated]
		private readonly int <CargoCount>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <InventoryCellCount>k__BackingField; //Field offset: 0x14

		public int CargoCount
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int InventoryCellCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Horizontal(int CargoCount, int InventoryCellCount) { }

		[CompilerGenerated]
		protected Horizontal(Horizontal original) { }

		[CompilerGenerated]
		public virtual VehicleCharacteristicTooltipData <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int CargoCount, out int InventoryCellCount) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(VehicleCharacteristicTooltipData other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Horizontal other) { }

		[CompilerGenerated]
		public int get_CargoCount() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_InventoryCellCount() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Horizontal left, Horizontal right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Horizontal left, Horizontal right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_CargoCount(int value) { }

		[CompilerGenerated]
		public void set_InventoryCellCount(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class Vertical : VehicleCharacteristicTooltipData, IEquatable<Vertical>
	{
		[CompilerGenerated]
		private readonly int <SeatCount>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <MaxSeatCount>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private readonly int <CargoCount>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly int <MaxCargoCount>k__BackingField; //Field offset: 0x1C
		[CompilerGenerated]
		private readonly int <InventoryCellCount>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly int <MaxInventoryCellCount>k__BackingField; //Field offset: 0x24
		[CompilerGenerated]
		private readonly int <CargoModulesCount>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly int <InventoryModulesCount>k__BackingField; //Field offset: 0x2C

		public int CargoCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int CargoModulesCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int InventoryCellCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int InventoryModulesCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int MaxCargoCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int MaxInventoryCellCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int MaxSeatCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int SeatCount
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Vertical(int SeatCount, int MaxSeatCount, int CargoCount, int MaxCargoCount, int InventoryCellCount, int MaxInventoryCellCount, int CargoModulesCount, int InventoryModulesCount) { }

		[CompilerGenerated]
		protected Vertical(Vertical original) { }

		[CompilerGenerated]
		public virtual VehicleCharacteristicTooltipData <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int SeatCount, out int MaxSeatCount, out int CargoCount, out int MaxCargoCount, out int InventoryCellCount, out int MaxInventoryCellCount, out int CargoModulesCount, out int InventoryModulesCount) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Vertical other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(VehicleCharacteristicTooltipData other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public int get_CargoCount() { }

		[CompilerGenerated]
		public int get_CargoModulesCount() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_InventoryCellCount() { }

		[CompilerGenerated]
		public int get_InventoryModulesCount() { }

		[CompilerGenerated]
		public int get_MaxCargoCount() { }

		[CompilerGenerated]
		public int get_MaxInventoryCellCount() { }

		[CompilerGenerated]
		public int get_MaxSeatCount() { }

		[CompilerGenerated]
		public int get_SeatCount() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Vertical left, Vertical right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Vertical left, Vertical right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_CargoCount(int value) { }

		[CompilerGenerated]
		public void set_CargoModulesCount(int value) { }

		[CompilerGenerated]
		public void set_InventoryCellCount(int value) { }

		[CompilerGenerated]
		public void set_InventoryModulesCount(int value) { }

		[CompilerGenerated]
		public void set_MaxCargoCount(int value) { }

		[CompilerGenerated]
		public void set_MaxInventoryCellCount(int value) { }

		[CompilerGenerated]
		public void set_MaxSeatCount(int value) { }

		[CompilerGenerated]
		public void set_SeatCount(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected VehicleCharacteristicTooltipData(VehicleCharacteristicTooltipData original) { }

	protected VehicleCharacteristicTooltipData() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract VehicleCharacteristicTooltipData <Clone>$() { }

	private static Vertical CreateVertical(VehicleTrunkInventorySettingsDescription trunkDescription, int seatsCount, VehicleTooltipOptions options) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(VehicleCharacteristicTooltipData other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	public static Vertical GetVerticalFromCar(CarDescription car, VehicleTooltipOptions options = 0) { }

	public static Vertical GetVerticalFromCarSlot(CarSlotDescription car, VehicleTooltipOptions options = 0) { }

	public static Vertical GetVerticalFromHelicopter(HelicopterDescription helicopter, VehicleTooltipOptions options = 0) { }

	public static Vertical GetVerticalFromHelicopterSlot(HelicopterSlotDescription helicopter, VehicleTooltipOptions options = 0) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(VehicleCharacteristicTooltipData left, VehicleCharacteristicTooltipData right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(VehicleCharacteristicTooltipData left, VehicleCharacteristicTooltipData right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

