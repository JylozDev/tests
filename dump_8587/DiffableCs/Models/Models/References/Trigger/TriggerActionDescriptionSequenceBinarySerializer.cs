namespace Models.References.Trigger;

[Extension]
public static class TriggerActionDescriptionSequenceBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<TriggerActionDescription> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<TriggerActionDescription> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadTriggerActionDescriptionSequence>b__1_0(IBinaryReadStream stream1, out TriggerActionDescription value1) { }

		internal void <WriteTriggerActionDescriptionSequence>b__0_0(IBinaryWriteStream stream1, TriggerActionDescription value1) { }

	}


	[Extension]
	public static bool TryReadTriggerActionDescriptionSequence(IBinaryReadStream stream0, out Sequence value0) { }

	[Extension]
	public static void WriteTriggerActionDescriptionSequence(IBinaryWriteStream stream0, Sequence value) { }

}

