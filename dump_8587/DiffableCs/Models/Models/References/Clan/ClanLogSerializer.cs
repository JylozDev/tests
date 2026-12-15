namespace Models.References.Clan;

public class ClanLogSerializer : ISerializer<ClanLogValue>
{

	public ClanLogSerializer() { }

	public override void Put(ClanLogValue value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out ClanLogValue value) { }

	private bool TryReadClanRank(out ClanRankDescription clanRank, IBinaryReadStream stream) { }

	private bool TryReadNickname(out string nickname, IBinaryReadStream stream) { }

	private bool TryReadPublicId(out long publicId, IBinaryReadStream stream) { }

	private void WriteClanRank(ClanRankDescription clanRank, IBinaryWriteStream stream) { }

	private void WriteNickname(string nickname, IBinaryWriteStream stream) { }

	private void WritePublicId(long publicId, IBinaryWriteStream stream) { }

}

