namespace Game.Global.Settings;

public static class ShaderWarmupLoader
{
	[CompilerGenerated]
	private struct <WarmUp>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ShaderWarmupCombinationDescription combination; //Field offset: 0x20
		public ShaderWarmupViewDescriptions descriptions; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<ShaderWarmupCombinationDescription> <>7__wrap1; //Field offset: 0x30
		private ShaderWarmupCombinationDescription <included>5__3; //Field offset: 0x48
		private TaskAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static bool <Suppressed>k__BackingField; //Field offset: 0x0

	public static bool Suppressed
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		 set { } //Length: 59
	}

	[CompilerGenerated]
	public static bool get_Suppressed() { }

	[CompilerGenerated]
	public static void set_Suppressed(bool value) { }

	[AsyncStateMachine(typeof(<WarmUp>d__4))]
	public static Task WarmUp(ShaderWarmupViewDescriptions descriptions, ShaderWarmupCombinationDescription combination) { }

}

