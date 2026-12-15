namespace Models.Replication.Cheats.CollidersListSerializer;

public class CollidersListSerializer : ICollidersListSerializer
{

	public CollidersListSerializer() { }

	public override void Decode(IBinaryReadStream stream, List<BoxColliderSerializerData> boxes) { }

	private void DecodeBox(IBinaryReadStream stream, BoxColliderSerializerData box) { }

	public override void Encode(IBinaryWriteStream stream, List<BoxColliderSerializerData> boxes) { }

	private void EncodeBox(IBinaryWriteStream stream, BoxColliderSerializerData box) { }

}

