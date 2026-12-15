namespace Game.Battle.Entities.DeferredOpen;

public abstract class DeferredOpenEntity : IEquatable<DeferredOpenEntity>
{
	internal class CarTrunk : DeferredOpenEntity, IEquatable<CarTrunk>
	{
		[CompilerGenerated]
		private readonly BreachStateEntityModel <BreachModel>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x18

		public BreachStateEntityModel BreachModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public int EntityId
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

		public CarTrunk(BreachStateEntityModel BreachModel, int EntityId) { }

		[CompilerGenerated]
		protected CarTrunk(CarTrunk original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual DeferredOpenEntity <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out BreachStateEntityModel BreachModel, out int EntityId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(DeferredOpenEntity other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CarTrunk other) { }

		[CompilerGenerated]
		public BreachStateEntityModel get_BreachModel() { }

		[CompilerGenerated]
		public int get_EntityId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CarTrunk left, CarTrunk right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CarTrunk left, CarTrunk right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_BreachModel(BreachStateEntityModel value) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Container : DeferredOpenEntity, IEquatable<Container>
	{
		[CompilerGenerated]
		private readonly ContainerModel <Model>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public ContainerModel Model
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Container(ContainerModel Model) { }

		[CompilerGenerated]
		protected Container(Container original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual DeferredOpenEntity <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out ContainerModel Model) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(DeferredOpenEntity other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Container other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public ContainerModel get_Model() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Container left, Container right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Container left, Container right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Model(ContainerModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class PlotContainer : DeferredOpenEntity, IEquatable<PlotContainer>
	{
		[CompilerGenerated]
		private readonly PlotContainerModel <Model>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public PlotContainerModel Model
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public PlotContainer(PlotContainerModel Model) { }

		[CompilerGenerated]
		protected PlotContainer(PlotContainer original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual DeferredOpenEntity <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out PlotContainerModel Model) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(DeferredOpenEntity other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PlotContainer other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public PlotContainerModel get_Model() { }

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
		public void set_Model(PlotContainerModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Shelving : DeferredOpenEntity, IEquatable<Shelving>
	{
		[CompilerGenerated]
		private readonly ShelvingModel <Model>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public ShelvingModel Model
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Shelving(ShelvingModel Model) { }

		[CompilerGenerated]
		protected Shelving(Shelving original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual DeferredOpenEntity <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out ShelvingModel Model) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(DeferredOpenEntity other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Shelving other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public ShelvingModel get_Model() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Shelving left, Shelving right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Shelving left, Shelving right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Model(ShelvingModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class StorageBox : DeferredOpenEntity, IEquatable<StorageBox>
	{
		[CompilerGenerated]
		private readonly StorageBoxModel <Model>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public StorageBoxModel Model
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public StorageBox(StorageBoxModel Model) { }

		[CompilerGenerated]
		protected StorageBox(StorageBox original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual DeferredOpenEntity <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out StorageBoxModel Model) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(DeferredOpenEntity other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(StorageBox other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public StorageBoxModel get_Model() { }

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
		public void set_Model(StorageBoxModel value) { }

		[CompilerGenerated]
		[NullableContext(1)]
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
	protected DeferredOpenEntity(DeferredOpenEntity original) { }

	protected DeferredOpenEntity() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract DeferredOpenEntity <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(DeferredOpenEntity other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(DeferredOpenEntity left, DeferredOpenEntity right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(DeferredOpenEntity left, DeferredOpenEntity right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

