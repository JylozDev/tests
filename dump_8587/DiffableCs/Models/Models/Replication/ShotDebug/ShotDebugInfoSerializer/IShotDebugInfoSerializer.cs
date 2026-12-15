namespace Models.Replication.ShotDebug.ShotDebugInfoSerializer;

public interface IShotDebugInfoSerializer
{

	public void Encode(ShotDebugInfo shotDebugInfo, IBinaryWriteStream stream) { }

	public bool TryDecode(IBinaryReadStream stream, out ShotDebugInfo shotDebugInfo) { }

}

