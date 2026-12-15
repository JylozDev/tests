namespace Models.Replication.ShotDebug.HitBoxShapesSerializer;

public interface IHitBoxShapesSerializer
{

	public void Encode(IBinaryWriteStream stream, HitBoxShapesData hitBoxShapesData) { }

	public bool TryDecode(IBinaryReadStream stream, out HitBoxShapesData hitBoxShapesData) { }

}

