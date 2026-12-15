namespace Models.Replication.Cheats.CollidersListSerializer;

public interface ICollidersListSerializer
{

	public void Decode(IBinaryReadStream stream, List<BoxColliderSerializerData> boxes) { }

	public void Encode(IBinaryWriteStream stream, List<BoxColliderSerializerData> boxes) { }

}

