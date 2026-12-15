namespace ClientCore.PhysicsDebug.IncomingPhysicsDebugDataModel;

public class IncomingPhysicsDebugDataModel : IIncomingPhysicsDebugDataModel
{
	private readonly List<PhysicsDebugTickData> _dataList; //Field offset: 0x10

	public IncomingPhysicsDebugDataModel() { }

	public override void Add(PhysicsDebugTickData data) { }

	public override void Clear() { }

	public override IEnumerable<PhysicsDebugTickData> Get() { }

}

