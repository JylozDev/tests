namespace Models.References.Interact;

[Extension]
public static class InteractDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadInteractDescription(IBinaryReadStream stream, out InteractDescription value) { }

	[Extension]
	public static void WriteInteractDescription(IBinaryWriteStream stream, InteractDescription value) { }

}

