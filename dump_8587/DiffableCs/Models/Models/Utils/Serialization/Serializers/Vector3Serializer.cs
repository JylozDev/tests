namespace Models.Utils.Serialization.Serializers;

public class Vector3Serializer : ISerializer<Vector3>
{

	public Vector3Serializer() { }

	public override void Put(Vector3 value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out Vector3 value) { }

}

