namespace Game.Battle.Inventory;

public abstract class CurrentInventoryModel : IEquatable<CurrentInventoryModel>
{
	[Nullable(0)]
	[NullableContext(1)]
	internal class Builder : CurrentInventoryModel, IExternal, IEquatable<Builder>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20

		public override int EntityId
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

		public Builder(int EntityId) { }

		[CompilerGenerated]
		protected Builder(Builder original) { }

		[CompilerGenerated]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Builder other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Builder left, Builder right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Builder left, Builder right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	internal class Buyer : CurrentInventoryModel, IExternal, IInventory, IEquatable<Buyer>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly int <InventoryEntityId>k__BackingField; //Field offset: 0x24
		[CompilerGenerated]
		private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x28

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public int InventoryEntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public override IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public Buyer(int entityId, int inventoryEntityId, BuyerEntityInventoryModel inventoryModel) { }

		[CompilerGenerated]
		protected Buyer(Buyer original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Buyer other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_InventoryEntityId() { }

		[CompilerGenerated]
		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Buyer left, Buyer right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Buyer left, Buyer right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class CarBench : CurrentInventoryModel, IExternal, IEquatable<CarBench>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20

		public override int EntityId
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

		public CarBench(int EntityId) { }

		[CompilerGenerated]
		protected CarBench(CarBench original) { }

		[CompilerGenerated]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CarBench other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CarBench left, CarBench right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CarBench left, CarBench right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	internal class CollectionTable : CurrentInventoryModel, IExternal, IInventory, IEquatable<CollectionTable>
	{
		[CompilerGenerated]
		private readonly CollectionInventoryModel <CollectionModel>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly EnumValue<CollectionTableSlotDescription> <CollectionTableSlot>k__BackingField; //Field offset: 0x30

		public CollectionInventoryModel CollectionModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public EnumValue<CollectionTableSlotDescription> CollectionTableSlot
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public override IInventoryModel InventoryModel
		{
			 get { } //Length: 5
		}

		public CollectionTable(ICollectionTableModel collectionModel) { }

		[CompilerGenerated]
		protected CollectionTable(CollectionTable original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CollectionTable other) { }

		[CompilerGenerated]
		public CollectionInventoryModel get_CollectionModel() { }

		[CompilerGenerated]
		public EnumValue<CollectionTableSlotDescription> get_CollectionTableSlot() { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CollectionTable left, CollectionTable right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CollectionTable left, CollectionTable right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class CopSalary : CurrentInventoryModel, IExternal, IInventory, IEquatable<CopSalary>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly InventoryRevealIdModel <RevealIdModel>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x30

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public override IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public InventoryRevealIdModel RevealIdModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public CopSalary(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		protected CopSalary(CopSalary original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CopSalary other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public InventoryRevealIdModel get_RevealIdModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CopSalary left, CopSalary right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CopSalary left, CopSalary right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public void set_InventoryModel(IInventoryModel value) { }

		[CompilerGenerated]
		public void set_RevealIdModel(InventoryRevealIdModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class HelicopterBench : CurrentInventoryModel, IExternal, IEquatable<HelicopterBench>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20

		public override int EntityId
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

		public HelicopterBench(int EntityId) { }

		[CompilerGenerated]
		protected HelicopterBench(HelicopterBench original) { }

		[CompilerGenerated]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(HelicopterBench other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(HelicopterBench left, HelicopterBench right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(HelicopterBench left, HelicopterBench right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class Hood : CurrentInventoryModel, IExternal, IEquatable<Hood>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20

		public override int EntityId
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

		public Hood(int EntityId) { }

		[CompilerGenerated]
		protected Hood(Hood original) { }

		[CompilerGenerated]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Hood other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Hood left, Hood right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Hood left, Hood right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	internal interface IExternal
	{

		public int EntityId
		{
			 get { } //Length: 0
		}

		public int get_EntityId() { }

	}

	internal interface IInventory
	{

		public IInventoryModel InventoryModel
		{
			 get { } //Length: 0
		}

		public IInventoryModel get_InventoryModel() { }

	}

	internal class Inventory : CurrentInventoryModel, IInventory, IEquatable<Inventory>
	{
		[CompilerGenerated]
		private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x20

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public override IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Inventory(IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		protected Inventory(Inventory original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Inventory other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Inventory left, Inventory right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Inventory left, Inventory right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_InventoryModel(IInventoryModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Loot : CurrentInventoryModel, IExternal, IInventory, IEquatable<Loot>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly InventoryRevealIdModel <RevealIdModel>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x30

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public override IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public InventoryRevealIdModel RevealIdModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Loot(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		protected Loot(Loot original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Loot other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public InventoryRevealIdModel get_RevealIdModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Loot left, Loot right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Loot left, Loot right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public void set_InventoryModel(IInventoryModel value) { }

		[CompilerGenerated]
		public void set_RevealIdModel(InventoryRevealIdModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class MoneyWorkbench : CurrentInventoryModel, IExternal, IEquatable<MoneyWorkbench>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20

		public override int EntityId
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

		public MoneyWorkbench(int EntityId) { }

		[CompilerGenerated]
		protected MoneyWorkbench(MoneyWorkbench original) { }

		[CompilerGenerated]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(MoneyWorkbench other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(MoneyWorkbench left, MoneyWorkbench right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(MoneyWorkbench left, MoneyWorkbench right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	internal class PersonalRepository : CurrentInventoryModel, IExternal, IInventory, IEquatable<PersonalRepository>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x28

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public override IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public PersonalRepository(int EntityId, IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		protected PersonalRepository(PersonalRepository original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PersonalRepository other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PersonalRepository left, PersonalRepository right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PersonalRepository left, PersonalRepository right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public void set_InventoryModel(IInventoryModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class PlotContainer : CurrentInventoryModel, IExternal, IInventory, IEquatable<PlotContainer>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly InventoryRevealIdModel <RevealIdModel>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x30

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public override IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public InventoryRevealIdModel RevealIdModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public PlotContainer(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		protected PlotContainer(PlotContainer original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PlotContainer other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public InventoryRevealIdModel get_RevealIdModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PlotContainer left, PlotContainer right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PlotContainer left, PlotContainer right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public void set_InventoryModel(IInventoryModel value) { }

		[CompilerGenerated]
		public void set_RevealIdModel(InventoryRevealIdModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class PlotLoot : CurrentInventoryModel, IExternal, IEquatable<PlotLoot>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly PlotLootDialogModel <PlotLootDialogModel>k__BackingField; //Field offset: 0x28

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public PlotLootDialogModel PlotLootDialogModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public PlotLoot(int lootEntityId, PlotLootDialogModel plotLootDialogModel, InventoryDialogType dialogType) { }

		[CompilerGenerated]
		protected PlotLoot(PlotLoot original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PlotLoot other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public PlotLootDialogModel get_PlotLootDialogModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PlotLoot left, PlotLoot right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PlotLoot left, PlotLoot right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

		public bool TryGetCurrentPage(out IInventoryModel inventoryModel, out int entityId) { }

	}

	internal class PoliceBadgeRepository : CurrentInventoryModel, IExternal, IInventory, IEquatable<PoliceBadgeRepository>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x28

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public override IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public PoliceBadgeRepository(int EntityId, IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		protected PoliceBadgeRepository(PoliceBadgeRepository original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PoliceBadgeRepository other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PoliceBadgeRepository left, PoliceBadgeRepository right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PoliceBadgeRepository left, PoliceBadgeRepository right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public void set_InventoryModel(IInventoryModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class RouletteInventory : CurrentInventoryModel, IExternal, IEquatable<RouletteInventory>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20

		public override int EntityId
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

		public RouletteInventory(int EntityId) { }

		[CompilerGenerated]
		protected RouletteInventory(RouletteInventory original) { }

		[CompilerGenerated]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RouletteInventory other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RouletteInventory left, RouletteInventory right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RouletteInventory left, RouletteInventory right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class Shelving : CurrentInventoryModel, IExternal, IEquatable<Shelving>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20

		public override int EntityId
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

		public Shelving(int EntityId) { }

		[CompilerGenerated]
		protected Shelving(Shelving original) { }

		[CompilerGenerated]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Shelving other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Shelving left, Shelving right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Shelving left, Shelving right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	internal class StorageBox : CurrentInventoryModel, IExternal, IInventory, IEquatable<StorageBox>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly InventoryRevealIdModel <RevealIdModel>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x30

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public override IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public InventoryRevealIdModel RevealIdModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public StorageBox(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		protected StorageBox(StorageBox original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(StorageBox other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public InventoryRevealIdModel get_RevealIdModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(StorageBox left, StorageBox right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(StorageBox left, StorageBox right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public void set_InventoryModel(IInventoryModel value) { }

		[CompilerGenerated]
		public void set_RevealIdModel(InventoryRevealIdModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Trader : CurrentInventoryModel, IExternal, IInventory, IEquatable<Trader>
	{
		[CompilerGenerated]
		private readonly TraderInventoryModel <TraderModel>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly DialogType <Type>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x2C

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public override IInventoryModel InventoryModel
		{
			 get { } //Length: 5
		}

		public TraderInventoryModel TraderModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public DialogType Type
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public Trader(TraderInventoryModel traderModel, DialogType type) { }

		[CompilerGenerated]
		protected Trader(Trader original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Trader other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public TraderInventoryModel get_TraderModel() { }

		[CompilerGenerated]
		public DialogType get_Type() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Trader left, Trader right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Trader left, Trader right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Trunk : CurrentInventoryModel, IExternal, IInventory, IEquatable<Trunk>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly InventoryRevealIdModel <RevealIdModel>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly TrunkModel <TrunkModel>k__BackingField; //Field offset: 0x38

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public override IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public InventoryRevealIdModel RevealIdModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public TrunkModel TrunkModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public Trunk(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		protected Trunk(Trunk original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Trunk other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public InventoryRevealIdModel get_RevealIdModel() { }

		[CompilerGenerated]
		public TrunkModel get_TrunkModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Trunk left, Trunk right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Trunk left, Trunk right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public void set_InventoryModel(IInventoryModel value) { }

		[CompilerGenerated]
		public void set_RevealIdModel(InventoryRevealIdModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class TrunkUpgrades : CurrentInventoryModel, IExternal, IEquatable<TrunkUpgrades>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20

		public override int EntityId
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

		public TrunkUpgrades(int EntityId) { }

		[CompilerGenerated]
		protected TrunkUpgrades(TrunkUpgrades original) { }

		[CompilerGenerated]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(TrunkUpgrades other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(TrunkUpgrades left, TrunkUpgrades right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(TrunkUpgrades left, TrunkUpgrades right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class Undercarriage : CurrentInventoryModel, IExternal, IEquatable<Undercarriage>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20

		public override int EntityId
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

		public Undercarriage(int EntityId) { }

		[CompilerGenerated]
		protected Undercarriage(Undercarriage original) { }

		[CompilerGenerated]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Undercarriage other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Undercarriage left, Undercarriage right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Undercarriage left, Undercarriage right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	internal class VehicleLoot : CurrentInventoryModel, IExternal, IInventory, IEquatable<VehicleLoot>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly InventoryRevealIdModel <RevealIdModel>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x30

		public override int EntityId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 159
		}

		public override IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public InventoryRevealIdModel RevealIdModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public VehicleLoot(int EntityId, InventoryRevealIdModel RevealIdModel, IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		protected VehicleLoot(VehicleLoot original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual CurrentInventoryModel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out InventoryRevealIdModel RevealIdModel, out IInventoryModel InventoryModel) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(CurrentInventoryModel other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(VehicleLoot other) { }

		[CompilerGenerated]
		public override int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override IInventoryModel get_InventoryModel() { }

		[CompilerGenerated]
		public InventoryRevealIdModel get_RevealIdModel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(VehicleLoot left, VehicleLoot right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(VehicleLoot left, VehicleLoot right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public void set_InventoryModel(IInventoryModel value) { }

		[CompilerGenerated]
		public void set_RevealIdModel(InventoryRevealIdModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[CompilerGenerated]
	private readonly InventoryDialogType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IRevealContainerModel <RevealContainerModel>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public private IRevealContainerModel RevealContainerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public InventoryDialogType Type
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected CurrentInventoryModel(InventoryDialogType Type) { }

	[CompilerGenerated]
	protected CurrentInventoryModel(CurrentInventoryModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract CurrentInventoryModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out InventoryDialogType Type) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CurrentInventoryModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IRevealContainerModel get_RevealContainerModel() { }

	[CompilerGenerated]
	public InventoryDialogType get_Type() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CurrentInventoryModel left, CurrentInventoryModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CurrentInventoryModel left, CurrentInventoryModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	private void set_RevealContainerModel(IRevealContainerModel value) { }

	[CompilerGenerated]
	public void set_Type(InventoryDialogType value) { }

	public void SetRevealContainerModel(IRevealContainerModel revealContainerModel) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

