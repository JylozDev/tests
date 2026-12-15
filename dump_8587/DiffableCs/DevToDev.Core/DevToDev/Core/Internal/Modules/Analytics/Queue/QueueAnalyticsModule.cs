namespace DevToDev.Core.Internal.Modules.Analytics.Queue;

internal class QueueAnalyticsModule : IQueueAnalyticsModule, IAnalyticsModule, IReleasable
{
	[CompilerGenerated]
	private struct <<CoppaControlEnable>b__43_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<GetApplicationVersion>b__16_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<GetCurrentLevel>b__21_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<GetDeviceId>b__15_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<GetTrackingAvailability>b__23_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<GetUserId>b__18_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<SendBufferedEvents>b__26_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<StartActivity>b__27_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<StopActivity>b__28_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		private struct <<SetIdentifiersListener>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass12_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public Action<Int64> listener; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		[AsyncStateMachine(typeof(<<SetIdentifiersListener>b__0>d))]
		internal Task <SetIdentifiersListener>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		private struct <<SetInitializationCompleteCallback>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass13_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public Action callback; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		[AsyncStateMachine(typeof(<<SetInitializationCompleteCallback>b__0>d))]
		internal Task <SetInitializationCompleteCallback>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		private struct <<SetUserCountingListener>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass14_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public Action<Boolean> listener; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		[AsyncStateMachine(typeof(<<SetUserCountingListener>b__0>d))]
		internal Task <SetUserCountingListener>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		private struct <<SetApplicationVersion>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass17_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string applicationVersion; //Field offset: 0x18

		public <>c__DisplayClass17_0() { }

		[AsyncStateMachine(typeof(<<SetApplicationVersion>b__0>d))]
		internal Task <SetApplicationVersion>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		private struct <<SetUserId>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass19_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string userId; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		[AsyncStateMachine(typeof(<<SetUserId>b__0>d))]
		internal Task <SetUserId>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		private struct <<ReplaceUserId>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass20_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string fromUserId; //Field offset: 0x18
		public string toUserId; //Field offset: 0x20

		public <>c__DisplayClass20_0() { }

		[AsyncStateMachine(typeof(<<ReplaceUserId>b__0>d))]
		internal Task <ReplaceUserId>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		private struct <<SetCurrentLevel>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass22_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public int level; //Field offset: 0x18

		public <>c__DisplayClass22_0() { }

		[AsyncStateMachine(typeof(<<SetCurrentLevel>b__0>d))]
		internal Task <SetCurrentLevel>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		private struct <<SetTrackingAvailability>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass24_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public bool value; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		[AsyncStateMachine(typeof(<<SetTrackingAvailability>b__0>d))]
		internal Task <SetTrackingAvailability>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		private struct <<Initialize>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass25_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string appKey; //Field offset: 0x18
		public string platformKey; //Field offset: 0x20
		public ELogLevel logLevel; //Field offset: 0x28
		public Nullable<Int32> currentLevel; //Field offset: 0x2C
		public string userId; //Field offset: 0x38
		public string applicationVersion; //Field offset: 0x40
		public Nullable<Boolean> trackingAvailable; //Field offset: 0x48

		public <>c__DisplayClass25_0() { }

		[AsyncStateMachine(typeof(<<Initialize>b__0>d))]
		internal Task <Initialize>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		private struct <<CustomEvent>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass29_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string eventName; //Field offset: 0x18
		public IReadOnlyDictionary<String, Object> parameters; //Field offset: 0x20

		public <>c__DisplayClass29_0() { }

		[AsyncStateMachine(typeof(<<CustomEvent>b__0>d))]
		internal Task <CustomEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		private struct <<StartProgressionEvent>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass30_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string eventName; //Field offset: 0x18
		public Nullable<Int32> difficulty; //Field offset: 0x20
		public string source; //Field offset: 0x28

		public <>c__DisplayClass30_0() { }

		[AsyncStateMachine(typeof(<<StartProgressionEvent>b__0>d))]
		internal Task <StartProgressionEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		private struct <<FinishProgressionEvent>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass31_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string eventName; //Field offset: 0x18
		public bool successfulCompletion; //Field offset: 0x20
		public int duration; //Field offset: 0x24
		public IReadOnlyDictionary<String, Int64> spent; //Field offset: 0x28
		public IReadOnlyDictionary<String, Int64> earned; //Field offset: 0x30

		public <>c__DisplayClass31_0() { }

		[AsyncStateMachine(typeof(<<FinishProgressionEvent>b__0>d))]
		internal Task <FinishProgressionEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		private struct <<VirtualCurrencyPayment>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass32_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string purchaseId; //Field offset: 0x18
		public string purchaseType; //Field offset: 0x20
		public int purchaseAmount; //Field offset: 0x28
		public int purchasePrice; //Field offset: 0x2C
		public string purchaseCurrency; //Field offset: 0x30

		public <>c__DisplayClass32_0() { }

		[AsyncStateMachine(typeof(<<VirtualCurrencyPayment>b__0>d))]
		internal Task <VirtualCurrencyPayment>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		private struct <<VirtualCurrencyPayment>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass33_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string purchaseId; //Field offset: 0x18
		public string purchaseType; //Field offset: 0x20
		public int purchaseAmount; //Field offset: 0x28
		public IReadOnlyDictionary<String, Int32> purchasePrice; //Field offset: 0x30

		public <>c__DisplayClass33_0() { }

		[AsyncStateMachine(typeof(<<VirtualCurrencyPayment>b__0>d))]
		internal Task <VirtualCurrencyPayment>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		private struct <<CurrencyAccrual>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass34_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public EAccrualType type; //Field offset: 0x18
		public string source; //Field offset: 0x20
		public string name; //Field offset: 0x28
		public int amount; //Field offset: 0x30

		public <>c__DisplayClass34_0() { }

		[AsyncStateMachine(typeof(<<CurrencyAccrual>b__0>d))]
		internal Task <CurrencyAccrual>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		private struct <<Tutorial>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass35_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public int step; //Field offset: 0x18

		public <>c__DisplayClass35_0() { }

		[AsyncStateMachine(typeof(<<Tutorial>b__0>d))]
		internal Task <Tutorial>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		private struct <<LevelUp>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass36_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public int level; //Field offset: 0x18
		public IReadOnlyDictionary<String, Int64> balances; //Field offset: 0x20

		public <>c__DisplayClass36_0() { }

		[AsyncStateMachine(typeof(<<LevelUp>b__0>d))]
		internal Task <LevelUp>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		private struct <<CurrentBalance>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass37_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public IReadOnlyDictionary<String, Int64> balance; //Field offset: 0x18

		public <>c__DisplayClass37_0() { }

		[AsyncStateMachine(typeof(<<CurrentBalance>b__0>d))]
		internal Task <CurrentBalance>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		private struct <<RealCurrencyPayment>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass38_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string orderId; //Field offset: 0x18
		public double price; //Field offset: 0x20
		public string productId; //Field offset: 0x28
		public string currencyCode; //Field offset: 0x30

		public <>c__DisplayClass38_0() { }

		[AsyncStateMachine(typeof(<<RealCurrencyPayment>b__0>d))]
		internal Task <RealCurrencyPayment>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		private struct <<SocialNetworkConnect>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass39_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string socialNetwork; //Field offset: 0x18

		public <>c__DisplayClass39_0() { }

		[AsyncStateMachine(typeof(<<SocialNetworkConnect>b__0>d))]
		internal Task <SocialNetworkConnect>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		private struct <<SocialNetworkPost>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass40_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string socialNetwork; //Field offset: 0x18
		public string postReason; //Field offset: 0x20

		public <>c__DisplayClass40_0() { }

		[AsyncStateMachine(typeof(<<SocialNetworkPost>b__0>d))]
		internal Task <SocialNetworkPost>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		private struct <<Referrer>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass41_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public IReadOnlyDictionary<EReferralProperty, String> utmData; //Field offset: 0x18

		public <>c__DisplayClass41_0() { }

		[AsyncStateMachine(typeof(<<Referrer>b__0>d))]
		internal Task <Referrer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		private struct <<AdImpression>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass42_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public QueueAnalyticsModule <>4__this; //Field offset: 0x10
		public string network; //Field offset: 0x18
		public double revenue; //Field offset: 0x20
		public string placement; //Field offset: 0x28
		public string unit; //Field offset: 0x30

		public <>c__DisplayClass42_0() { }

		[AsyncStateMachine(typeof(<<AdImpression>b__0>d))]
		internal Task <AdImpression>b__0() { }

	}

	[CompilerGenerated]
	private struct <AdImpression>d__42 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string network; //Field offset: 0x28
		public double revenue; //Field offset: 0x30
		public string placement; //Field offset: 0x38
		public string unit; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CoppaControlEnable>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CurrencyAccrual>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public EAccrualType type; //Field offset: 0x28
		public string source; //Field offset: 0x30
		public string name; //Field offset: 0x38
		public int amount; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CurrentBalance>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public IReadOnlyDictionary<String, Int64> balance; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <CustomEvent>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string eventName; //Field offset: 0x28
		public IReadOnlyDictionary<String, Object> parameters; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FinishProgressionEvent>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string eventName; //Field offset: 0x28
		public bool successfulCompletion; //Field offset: 0x30
		public int duration; //Field offset: 0x34
		public IReadOnlyDictionary<String, Int64> spent; //Field offset: 0x38
		public IReadOnlyDictionary<String, Int64> earned; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetApplicationVersion>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetCurrentLevel>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetDeviceId>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetTrackingAvailability>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetUserId>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__25 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string appKey; //Field offset: 0x28
		public string platformKey; //Field offset: 0x30
		public ELogLevel logLevel; //Field offset: 0x38
		public Nullable<Int32> currentLevel; //Field offset: 0x3C
		public string userId; //Field offset: 0x48
		public string applicationVersion; //Field offset: 0x50
		public Nullable<Boolean> trackingAvailable; //Field offset: 0x58
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LevelUp>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public int level; //Field offset: 0x28
		public IReadOnlyDictionary<String, Int64> balances; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RealCurrencyPayment>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string orderId; //Field offset: 0x28
		public double price; //Field offset: 0x30
		public string productId; //Field offset: 0x38
		public string currencyCode; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Referrer>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public IReadOnlyDictionary<EReferralProperty, String> utmData; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReplaceUserId>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string fromUserId; //Field offset: 0x28
		public string toUserId; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendBufferedEvents>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetApplicationVersion>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string applicationVersion; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetCurrentLevel>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public int level; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetIdentifiersListener>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public Action<Int64> listener; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetInitializationCompleteCallback>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public Action callback; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetTrackingAvailability>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public bool value; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetUserCountingListener>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public Action<Boolean> listener; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetUserId>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string userId; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SocialNetworkConnect>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string socialNetwork; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SocialNetworkPost>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string socialNetwork; //Field offset: 0x28
		public string postReason; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartActivity>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartProgressionEvent>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string eventName; //Field offset: 0x28
		public Nullable<Int32> difficulty; //Field offset: 0x30
		public string source; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StopActivity>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Tutorial>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public int step; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <VirtualCurrencyPayment>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string purchaseId; //Field offset: 0x28
		public string purchaseType; //Field offset: 0x30
		public int purchaseAmount; //Field offset: 0x38
		public int purchasePrice; //Field offset: 0x3C
		public string purchaseCurrency; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <VirtualCurrencyPayment>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public QueueAnalyticsModule <>4__this; //Field offset: 0x20
		public string purchaseId; //Field offset: 0x28
		public string purchaseType; //Field offset: 0x30
		public int purchaseAmount; //Field offset: 0x38
		public IReadOnlyDictionary<String, Int32> purchasePrice; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IRestrictionAnalyticsModule restriction; //Field offset: 0x10
	private ITaskQueue mainQueue; //Field offset: 0x18
	private bool isCoppaControlEnabled; //Field offset: 0x20

	public override bool IsInitialized
	{
		 get { } //Length: 70
	}

	public QueueAnalyticsModule(IRestrictionAnalyticsModule restriction, ITaskQueue mainQueue) { }

	[AsyncStateMachine(typeof(<<CoppaControlEnable>b__43_0>d))]
	[CompilerGenerated]
	private Task <CoppaControlEnable>b__43_0() { }

	[AsyncStateMachine(typeof(<<GetApplicationVersion>b__16_0>d))]
	[CompilerGenerated]
	private Task<String> <GetApplicationVersion>b__16_0() { }

	[AsyncStateMachine(typeof(<<GetCurrentLevel>b__21_0>d))]
	[CompilerGenerated]
	private Task<Int32> <GetCurrentLevel>b__21_0() { }

	[AsyncStateMachine(typeof(<<GetDeviceId>b__15_0>d))]
	[CompilerGenerated]
	private Task<String> <GetDeviceId>b__15_0() { }

	[AsyncStateMachine(typeof(<<GetTrackingAvailability>b__23_0>d))]
	[CompilerGenerated]
	private Task<Boolean> <GetTrackingAvailability>b__23_0() { }

	[AsyncStateMachine(typeof(<<GetUserId>b__18_0>d))]
	[CompilerGenerated]
	private Task<String> <GetUserId>b__18_0() { }

	[AsyncStateMachine(typeof(<<SendBufferedEvents>b__26_0>d))]
	[CompilerGenerated]
	private Task <SendBufferedEvents>b__26_0() { }

	[AsyncStateMachine(typeof(<<StartActivity>b__27_0>d))]
	[CompilerGenerated]
	private Task <StartActivity>b__27_0() { }

	[AsyncStateMachine(typeof(<<StopActivity>b__28_0>d))]
	[CompilerGenerated]
	private Task <StopActivity>b__28_0() { }

	[AsyncStateMachine(typeof(<AdImpression>d__42))]
	public override Task AdImpression(string network, double revenue, string placement, string unit) { }

	[AsyncStateMachine(typeof(<CoppaControlEnable>d__43))]
	public override Task CoppaControlEnable() { }

	[AsyncStateMachine(typeof(<CurrencyAccrual>d__34))]
	public override Task CurrencyAccrual(EAccrualType type, string source, string name, int amount) { }

	[AsyncStateMachine(typeof(<CurrentBalance>d__37))]
	public override Task CurrentBalance(IReadOnlyDictionary<String, Int64> balance) { }

	[AsyncStateMachine(typeof(<CustomEvent>d__29))]
	public override Task CustomEvent(string eventName, IReadOnlyDictionary<String, Object> parameters) { }

	[AsyncStateMachine(typeof(<FinishProgressionEvent>d__31))]
	public override Task FinishProgressionEvent(string eventName, bool successfulCompletion, int duration, IReadOnlyDictionary<String, Int64> spent, IReadOnlyDictionary<String, Int64> earned) { }

	public override bool get_IsInitialized() { }

	public override string GetActiveUserIdInternal() { }

	[AsyncStateMachine(typeof(<GetApplicationVersion>d__16))]
	public override Task<String> GetApplicationVersion() { }

	public override bool GetCountingFlagInternal() { }

	[AsyncStateMachine(typeof(<GetCurrentLevel>d__21))]
	public override Task<Int32> GetCurrentLevel() { }

	[AsyncStateMachine(typeof(<GetDeviceId>d__15))]
	public override Task<String> GetDeviceId() { }

	public override string GetSdkFolderPath() { }

	public override string GetSdkVersion() { }

	[AsyncStateMachine(typeof(<GetTrackingAvailability>d__23))]
	public override Task<Boolean> GetTrackingAvailability() { }

	[AsyncStateMachine(typeof(<GetUserId>d__18))]
	public override Task<String> GetUserId() { }

	public override IDictionary<String, Int32> GetUsersDataInternal() { }

	[AsyncStateMachine(typeof(<Initialize>d__25))]
	public override Task Initialize(string appKey, string platformKey, ELogLevel logLevel, Nullable<Int32> currentLevel, string userId, string applicationVersion, Nullable<Boolean> trackingAvailable) { }

	[AsyncStateMachine(typeof(<LevelUp>d__36))]
	public override Task LevelUp(int level, IReadOnlyDictionary<String, Int64> balances) { }

	[AsyncStateMachine(typeof(<RealCurrencyPayment>d__38))]
	public override Task RealCurrencyPayment(string orderId, double price, string productId, string currencyCode) { }

	[AsyncStateMachine(typeof(<Referrer>d__41))]
	public override Task Referrer(IReadOnlyDictionary<EReferralProperty, String> utmData) { }

	public override void Release() { }

	[AsyncStateMachine(typeof(<ReplaceUserId>d__20))]
	public override Task ReplaceUserId(string fromUserId, string toUserId) { }

	[AsyncStateMachine(typeof(<SendBufferedEvents>d__26))]
	public override Task SendBufferedEvents() { }

	[AsyncStateMachine(typeof(<SetApplicationVersion>d__17))]
	public override Task SetApplicationVersion(string applicationVersion) { }

	[AsyncStateMachine(typeof(<SetCurrentLevel>d__22))]
	public override Task SetCurrentLevel(int level) { }

	[AsyncStateMachine(typeof(<SetIdentifiersListener>d__12))]
	public override Task SetIdentifiersListener(Action<Int64> listener) { }

	[AsyncStateMachine(typeof(<SetInitializationCompleteCallback>d__13))]
	public override Task SetInitializationCompleteCallback(Action callback) { }

	[AsyncStateMachine(typeof(<SetTrackingAvailability>d__24))]
	public override Task SetTrackingAvailability(bool value) { }

	[AsyncStateMachine(typeof(<SetUserCountingListener>d__14))]
	public override Task SetUserCountingListener(Action<Boolean> listener) { }

	[AsyncStateMachine(typeof(<SetUserId>d__19))]
	public override Task SetUserId(string userId) { }

	[AsyncStateMachine(typeof(<SocialNetworkConnect>d__39))]
	public override Task SocialNetworkConnect(string socialNetwork) { }

	[AsyncStateMachine(typeof(<SocialNetworkPost>d__40))]
	public override Task SocialNetworkPost(string socialNetwork, string postReason) { }

	[AsyncStateMachine(typeof(<StartActivity>d__27))]
	public override Task StartActivity() { }

	[AsyncStateMachine(typeof(<StartProgressionEvent>d__30))]
	public override Task StartProgressionEvent(string eventName, Nullable<Int32> difficulty, string source) { }

	[AsyncStateMachine(typeof(<StopActivity>d__28))]
	public override Task StopActivity() { }

	[AsyncStateMachine(typeof(<Tutorial>d__35))]
	public override Task Tutorial(int step) { }

	[AsyncStateMachine(typeof(<VirtualCurrencyPayment>d__32))]
	public override Task VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, int purchasePrice, string purchaseCurrency) { }

	[AsyncStateMachine(typeof(<VirtualCurrencyPayment>d__33))]
	public override Task VirtualCurrencyPayment(string purchaseId, string purchaseType, int purchaseAmount, IReadOnlyDictionary<String, Int32> purchasePrice) { }

}

