namespace Models.Replication.ClanSummaryDataSerializer;

public class ClanSummaryDataSerializer : IClanSummaryDataSerializer
{

	public ClanSummaryDataSerializer() { }

	public override bool TryRead(IBinaryReadStream stream, out string id, out string name, out string tag, out int membersCount, out ClanEnterTypeDescription enterType, out ClanLanguageDescription language, out ClanEmblemDescription emblem, out string description, out string leaderName, out int ownedConquestObjectCount, out int ownedConquestSectorsCount) { }

	public override bool TryRead(IBinaryReadStream stream, out string name, out string tag, out int membersCount, out ClanEnterTypeDescription enterType, out ClanLanguageDescription language, out ClanEmblemDescription emblem, out string description, out string leaderName, out int ownedConquestObjectCount, out int ownedConquestSectorsCount) { }

	public override void Write(IBinaryWriteStream stream, string id, string name, string tag, int membersCount, ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description, string leaderName, int ownedConquestObjectCount, int ownedConquestSectorsCount) { }

	public override void Write(IBinaryWriteStream stream, string name, string tag, int membersCount, ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description, string leaderName, int ownedConquestObjectCount, int ownedConquestSectorsCount) { }

}

