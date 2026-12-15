namespace ClientCore.Payments;

public abstract class PaymentError : IEquatable<PaymentError>
{
	internal class BannedError : PaymentError, IEquatable<BannedError>
	{
		[CompilerGenerated]
		private readonly string <Slug>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string Slug
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public BannedError(string Slug, string Reason) { }

		[CompilerGenerated]
		protected BannedError(BannedError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual PaymentError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Slug, out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PaymentError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(BannedError other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Slug() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(BannedError left, BannedError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(BannedError left, BannedError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Slug(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class Error : PaymentError, IEquatable<Error>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public Error(string Reason) { }

		[CompilerGenerated]
		protected Error(Error original) { }

		[CompilerGenerated]
		public virtual PaymentError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(0)]
		public void Deconstruct(out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PaymentError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Error other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Error left, Error right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Error left, Error right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	internal class RejectedError : PaymentError, IEquatable<RejectedError>
	{
		[CompilerGenerated]
		private readonly string <Slug>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string Slug
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public RejectedError(string Slug, string Reason) { }

		[CompilerGenerated]
		protected RejectedError(RejectedError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual PaymentError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Slug, out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PaymentError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RejectedError other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Slug() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RejectedError left, RejectedError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RejectedError left, RejectedError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Slug(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class StoreUnavailableError : PaymentError, IEquatable<StoreUnavailableError>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public StoreUnavailableError(string Reason) { }

		[CompilerGenerated]
		protected StoreUnavailableError(StoreUnavailableError original) { }

		[CompilerGenerated]
		public virtual PaymentError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(0)]
		public void Deconstruct(out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PaymentError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(StoreUnavailableError other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(StoreUnavailableError left, StoreUnavailableError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(StoreUnavailableError left, StoreUnavailableError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[CompilerGenerated]
	private readonly string <Reason>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public string Reason
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected PaymentError(string Reason) { }

	[CompilerGenerated]
	protected PaymentError(PaymentError original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract PaymentError <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Reason) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(PaymentError other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Reason() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(PaymentError left, PaymentError right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(PaymentError left, PaymentError right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Reason(string value) { }

	public virtual string ToString() { }

}

