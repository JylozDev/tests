namespace Models.Replication.NetworkPacketHeader;

[Extension]
public static class BattleNetworkPacketExtensions
{

	[Extension]
	public static bool TryReadBattleNetworkPacketType(IBinaryReadStream stream, out BattleNetworkPacketType battleNetworkPacketType) { }

	[Extension]
	public static void WriteBattleNetworkPacketType(IBinaryWriteStream stream, BattleNetworkPacketType battleNetworkPacketType) { }

}

