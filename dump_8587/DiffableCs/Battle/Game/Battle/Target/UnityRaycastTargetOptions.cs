namespace Game.Battle.Target;

[Nullable(0)]
[NullableContext(1)]
public abstract class UnityRaycastTargetOptions : IEquatable<UnityRaycastTargetOptions>
{
	[NullableContext(0)]
	internal class ByDistance : UnityRaycastTargetOptions, IEquatable<ByDistance>
	{
		[CompilerGenerated]
		private readonly float <Distance>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly float <SqrDistance>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private readonly IPositionModel <PositionModel>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly RaycastTargetOptions <Options>k__BackingField; //Field offset: 0x20

		public float Distance
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public RaycastTargetOptions Options
		{
			[CompilerGenerated]
			 get { } //Length: 17
			[CompilerGenerated]
			 set { } //Length: 14
		}

		public IPositionModel PositionModel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public virtual RaycastTargetOptions RaycastTargetOptions
		{
			 get { } //Length: 17
		}

		public float SqrDistance
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public ByDistance(float Distance, float SqrDistance, IPositionModel PositionModel, RaycastTargetOptions Options) { }

		[CompilerGenerated]
		protected ByDistance(ByDistance original) { }

		public ByDistance(float Distance, IPositionModel PositionModel, RaycastTargetOptions Options) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual UnityRaycastTargetOptions <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out float Distance, out float SqrDistance, out IPositionModel PositionModel, out RaycastTargetOptions Options) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ByDistance other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(UnityRaycastTargetOptions other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public float get_Distance() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public RaycastTargetOptions get_Options() { }

		[CompilerGenerated]
		public IPositionModel get_PositionModel() { }

		public virtual RaycastTargetOptions get_RaycastTargetOptions() { }

		[CompilerGenerated]
		public float get_SqrDistance() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ByDistance left, ByDistance right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ByDistance left, ByDistance right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Distance(float value) { }

		[CompilerGenerated]
		public void set_Options(RaycastTargetOptions value) { }

		[CompilerGenerated]
		public void set_PositionModel(IPositionModel value) { }

		[CompilerGenerated]
		public void set_SqrDistance(float value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ByEntity : UnityRaycastTargetOptions, IEquatable<ByEntity>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly RaycastTargetOptions <Options>k__BackingField; //Field offset: 0x14

		public int EntityId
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

		public RaycastTargetOptions Options
		{
			[CompilerGenerated]
			 get { } //Length: 17
			[CompilerGenerated]
			 set { } //Length: 14
		}

		public virtual RaycastTargetOptions RaycastTargetOptions
		{
			 get { } //Length: 17
		}

		public ByEntity(int EntityId, RaycastTargetOptions Options) { }

		[CompilerGenerated]
		protected ByEntity(ByEntity original) { }

		[CompilerGenerated]
		public virtual UnityRaycastTargetOptions <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out RaycastTargetOptions Options) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(UnityRaycastTargetOptions other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ByEntity other) { }

		[CompilerGenerated]
		public int get_EntityId() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public RaycastTargetOptions get_Options() { }

		public virtual RaycastTargetOptions get_RaycastTargetOptions() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ByEntity left, ByEntity right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ByEntity left, ByEntity right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public void set_Options(RaycastTargetOptions value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ByEntityHit : UnityRaycastTargetOptions, IEquatable<ByEntityHit>
	{
		[CompilerGenerated]
		private readonly int <EntityId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly float <HitDistance>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private readonly float <HitSqrDistance>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly RaycastTargetOptions <Options>k__BackingField; //Field offset: 0x1C

		public int EntityId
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

		public float HitDistance
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public float HitSqrDistance
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public RaycastTargetOptions Options
		{
			[CompilerGenerated]
			 get { } //Length: 17
			[CompilerGenerated]
			 set { } //Length: 14
		}

		public virtual RaycastTargetOptions RaycastTargetOptions
		{
			 get { } //Length: 17
		}

		public ByEntityHit(int EntityId, float HitDistance, float HitSqrDistance, RaycastTargetOptions Options) { }

		[CompilerGenerated]
		protected ByEntityHit(ByEntityHit original) { }

		public ByEntityHit(int EntityId, float HitDistance, RaycastTargetOptions Options) { }

		[CompilerGenerated]
		public virtual UnityRaycastTargetOptions <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out float HitDistance, out float HitSqrDistance, out RaycastTargetOptions Options) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ByEntityHit other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(UnityRaycastTargetOptions other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public int get_EntityId() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public float get_HitDistance() { }

		[CompilerGenerated]
		public float get_HitSqrDistance() { }

		[CompilerGenerated]
		public RaycastTargetOptions get_Options() { }

		public virtual RaycastTargetOptions get_RaycastTargetOptions() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ByEntityHit left, ByEntityHit right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ByEntityHit left, ByEntityHit right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EntityId(int value) { }

		[CompilerGenerated]
		public void set_HitDistance(float value) { }

		[CompilerGenerated]
		public void set_HitSqrDistance(float value) { }

		[CompilerGenerated]
		public void set_Options(RaycastTargetOptions value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Composite : UnityRaycastTargetOptions, IEquatable<Composite>
	{
		[CompilerGenerated]
		private readonly UnityRaycastTargetOptions[] <Options>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public UnityRaycastTargetOptions[] Options
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public virtual RaycastTargetOptions RaycastTargetOptions
		{
			 get { } //Length: 15
		}

		public Composite(UnityRaycastTargetOptions[] Options) { }

		[CompilerGenerated]
		protected Composite(Composite original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual UnityRaycastTargetOptions <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out UnityRaycastTargetOptions[] Options) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(UnityRaycastTargetOptions other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Composite other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public UnityRaycastTargetOptions[] get_Options() { }

		public virtual RaycastTargetOptions get_RaycastTargetOptions() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Composite left, Composite right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Composite left, Composite right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Options(UnityRaycastTargetOptions[] value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Dynamic : UnityRaycastTargetOptions, IEquatable<Dynamic>
	{
		[CompilerGenerated]
		private readonly Func<UnityRaycastTargetOptions> <OptionAction>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public Func<UnityRaycastTargetOptions> OptionAction
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public virtual RaycastTargetOptions RaycastTargetOptions
		{
			 get { } //Length: 91
		}

		public Dynamic(Func<UnityRaycastTargetOptions> OptionAction) { }

		[CompilerGenerated]
		protected Dynamic(Dynamic original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual UnityRaycastTargetOptions <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out Func<UnityRaycastTargetOptions>& OptionAction) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(UnityRaycastTargetOptions other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Dynamic other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public Func<UnityRaycastTargetOptions> get_OptionAction() { }

		public virtual RaycastTargetOptions get_RaycastTargetOptions() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Dynamic left, Dynamic right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Dynamic left, Dynamic right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_OptionAction(Func<UnityRaycastTargetOptions> value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public abstract RaycastTargetOptions RaycastTargetOptions
	{
		 get { } //Length: 0
	}

	protected UnityRaycastTargetOptions() { }

	[CompilerGenerated]
	protected UnityRaycastTargetOptions(UnityRaycastTargetOptions original) { }

	[CompilerGenerated]
	public abstract UnityRaycastTargetOptions <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(UnityRaycastTargetOptions other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	public abstract RaycastTargetOptions get_RaycastTargetOptions() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(UnityRaycastTargetOptions left, UnityRaycastTargetOptions right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(UnityRaycastTargetOptions left, UnityRaycastTargetOptions right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

