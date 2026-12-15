namespace Models.Replication.ShotDebug.HitBoxShapesSerializer;

public class HitBoxShapesSerializer : IHitBoxShapesSerializer
{

	public HitBoxShapesSerializer() { }

	public override void Encode(IBinaryWriteStream stream, HitBoxShapesData hitBoxShapesData) { }

	private void EncodeBox(IBinaryWriteStream stream, HitBoxBoxShape box) { }

	private void EncodeCapsule(IBinaryWriteStream stream, HitBoxCapsuleShape capsule) { }

	private void EncodeSphere(IBinaryWriteStream stream, HitBoxSphereShape sphere) { }

	public override bool TryDecode(IBinaryReadStream stream, out HitBoxShapesData hitBoxShapesData) { }

	private bool TryDecodeBox(IBinaryReadStream stream, out HitBoxBoxShape box) { }

	private bool TryDecodeCapsule(IBinaryReadStream stream, out HitBoxCapsuleShape capsule) { }

	private bool TryDecodeSphere(IBinaryReadStream stream, out HitBoxSphereShape sphere) { }

}

