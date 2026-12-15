namespace Models.References.Party;

[Extension]
public static class PartyConfigBinarySerializer
{

	[Extension]
	public static bool TryReadPartyConfig(IBinaryReadStream stream0, out PartyConfig value0) { }

	[Extension]
	public static void WritePartyConfig(IBinaryWriteStream stream0, PartyConfig value) { }

}

