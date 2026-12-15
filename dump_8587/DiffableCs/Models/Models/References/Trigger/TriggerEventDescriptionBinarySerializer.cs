namespace Models.References.Trigger;

[Extension]
public static class TriggerEventDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadTriggerEventDescription(IBinaryReadStream stream, out TriggerEventDescription value) { }

	[Extension]
	public static void WriteTriggerEventDescription(IBinaryWriteStream stream, TriggerEventDescription value) { }

}

