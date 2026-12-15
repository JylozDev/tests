namespace Models.References.Trigger;

[Extension]
public static class TriggerActionDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadTriggerActionDescription(IBinaryReadStream stream, out TriggerActionDescription value) { }

	[Extension]
	public static void WriteTriggerActionDescription(IBinaryWriteStream stream, TriggerActionDescription value) { }

}

