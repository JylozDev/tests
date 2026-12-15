namespace Models.Utils.Serialization.Serializers;

public class Float3Serializer : ISerializer<float3>
{

	public Float3Serializer() { }

	public override void Put(float3 value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out float3 value) { }

}

