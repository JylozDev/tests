namespace Models.Replication.PhysicsDebug.PhysicsDebugTickDataSerializer;

public interface IPhysicsDebugTickDataSerializer
{

	public void Encode(IBinaryWriteStream stream, PhysicsDebugTickData data) { }

	public bool TryDecode(IBinaryReadStream stream, out PhysicsDebugTickData data) { }

}

