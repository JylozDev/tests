namespace Models.Utils.Serialization.Serializers;

public class QuaternionSerializer : ISerializer<Quaternion>
{

	public QuaternionSerializer() { }

	public override void Put(Quaternion value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out Quaternion value) { }

}

