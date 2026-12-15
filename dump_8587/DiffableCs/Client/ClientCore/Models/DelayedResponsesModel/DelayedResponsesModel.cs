namespace ClientCore.Models.DelayedResponsesModel;

public class DelayedResponsesModel : IDelayedResponsesModel
{
	[CompilerGenerated]
	private struct <WaitResponse>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<DelayedResponse`1<T>> <>t__builder; //Field offset: 0x0
		public DelayedResponsesModel <>4__this; //Field offset: 0x0
		public int requestId; //Field offset: 0x0
		public ISerializer<T> serializer; //Field offset: 0x0
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private abstract class RawResponse : IEquatable<RawResponse>
	{
		[Nullable(0)]
		internal class ClearError : RawResponse, IEquatable<ClearError>
		{

			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				 get { } //Length: 77
			}

			[CompilerGenerated]
			protected ClearError(ClearError original) { }

			public ClearError() { }

			[CompilerGenerated]
			public virtual RawResponse <Clone>$() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(RawResponse other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(ClearError other) { }

			[CompilerGenerated]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(ClearError left, ClearError right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(ClearError left, ClearError right) { }

			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public virtual string ToString() { }

		}

		[NullableContext(0)]
		internal class Result : RawResponse, IEquatable<Result>
		{
			[CompilerGenerated]
			private readonly IBinaryReadStream <Stream>k__BackingField; //Field offset: 0x10

			[CompilerGenerated]
			[Nullable(1)]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				[NullableContext(1)]
				 get { } //Length: 77
			}

			public IBinaryReadStream Stream
			{
				[CompilerGenerated]
				 get { } //Length: 5
				[CompilerGenerated]
				 set { } //Length: 13
			}

			public Result(IBinaryReadStream Stream) { }

			[CompilerGenerated]
			protected Result(Result original) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual RawResponse <Clone>$() { }

			[CompilerGenerated]
			public void Deconstruct(out IBinaryReadStream Stream) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(RawResponse other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(Result other) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public IBinaryReadStream get_Stream() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(Result left, Result right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(Result left, Result right) { }

			[CompilerGenerated]
			[NullableContext(1)]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public void set_Stream(IBinaryReadStream value) { }

			[CompilerGenerated]
			[NullableContext(1)]
			public virtual string ToString() { }

		}

		[Nullable(0)]
		internal class TimeoutError : RawResponse, IEquatable<TimeoutError>
		{

			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				 get { } //Length: 77
			}

			[CompilerGenerated]
			protected TimeoutError(TimeoutError original) { }

			public TimeoutError() { }

			[CompilerGenerated]
			public virtual RawResponse <Clone>$() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(object obj) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public virtual bool Equals(RawResponse other) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public override bool Equals(TimeoutError other) { }

			[CompilerGenerated]
			protected virtual Type get_EqualityContract() { }

			[CompilerGenerated]
			public virtual int GetHashCode() { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Equality(TimeoutError left, TimeoutError right) { }

			[CompilerGenerated]
			[NullableContext(2)]
			public static bool op_Inequality(TimeoutError left, TimeoutError right) { }

			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder) { }

			[CompilerGenerated]
			public virtual string ToString() { }

		}


		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected RawResponse(RawResponse original) { }

		protected RawResponse() { }

		[CompilerGenerated]
		public abstract RawResponse <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RawResponse other) { }

		[CompilerGenerated]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RawResponse left, RawResponse right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RawResponse left, RawResponse right) { }

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	private class RequestWithDelayedResponse
	{
		[CompilerGenerated]
		private readonly int <Id>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly long <Ts>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly IDeferred<RawResponse> <Deferred>k__BackingField; //Field offset: 0x20

		public IDeferred<RawResponse> Deferred
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public int Id
		{
			[CompilerGenerated]
			 get { } //Length: 95
		}

		public long Ts
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public RequestWithDelayedResponse(int id, long ts, IDeferred<RawResponse> deferred) { }

		[CompilerGenerated]
		public IDeferred<RawResponse> get_Deferred() { }

		[CompilerGenerated]
		public int get_Id() { }

		[CompilerGenerated]
		public long get_Ts() { }

	}

	private const long _responseTimeout = 4000; //Field offset: 0x0
	private readonly RawResponse _timeout; //Field offset: 0x10
	private readonly RawResponse _clear; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly Dictionary<Int32, RequestWithDelayedResponse> _requests; //Field offset: 0x28
	private readonly ILinkedQueue<Int32> _linkedQueue; //Field offset: 0x30

	public DelayedResponsesModel(INow now) { }

	public override void Clear() { }

	private DelayedResponse<T> ParseRawResponse(IBinaryReadStream stream, ISerializer<T> serializer) { }

	private void Response(RequestWithDelayedResponse requestWithDelayedResponse, RawResponse response) { }

	public override void ResponseReceived(int requestId, IBinaryReadStream stream) { }

	public override void Update() { }

	[AsyncStateMachine(typeof(<WaitResponse>d__7`1))]
	public override IAwaiter<DelayedResponse`1<T>> WaitResponse(int requestId, ISerializer<T> serializer) { }

	private IAwaiter<RawResponse> WaitResponse(int requestId) { }

}

