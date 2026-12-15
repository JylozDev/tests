namespace ClientCore.PhysicsDebug.IncomingPhysicsDebugDataModel;

public interface IIncomingPhysicsDebugDataModel
{

	public void Add(PhysicsDebugTickData data) { }

	public void Clear() { }

	public IEnumerable<PhysicsDebugTickData> Get() { }

}

