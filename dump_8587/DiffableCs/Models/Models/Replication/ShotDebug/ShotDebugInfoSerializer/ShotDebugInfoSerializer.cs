namespace Models.Replication.ShotDebug.ShotDebugInfoSerializer;

public class ShotDebugInfoSerializer : IShotDebugInfoSerializer
{
	private readonly IHitBoxShapesSerializer _hitBoxShapesSerializer; //Field offset: 0x10

	public ShotDebugInfoSerializer() { }

	public override void Encode(ShotDebugInfo shotDebugInfo, IBinaryWriteStream stream) { }

	private void EncodePart(IBinaryWriteStream stream, ShotPartDebugInfo part) { }

	public override bool TryDecode(IBinaryReadStream stream, out ShotDebugInfo shotDebugInfo) { }

	private bool TryDecodePart(IBinaryReadStream stream, out ShotPartDebugInfo part) { }

}

