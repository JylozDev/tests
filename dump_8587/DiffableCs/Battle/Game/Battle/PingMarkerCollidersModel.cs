namespace Game.Battle;

public class PingMarkerCollidersModel
{
	private readonly Dictionary<Collider, PingMarkerInfo> _dict; //Field offset: 0x10

	public PingMarkerCollidersModel() { }

	public void Add(ITargetObject targetObject, PingMarkTypeDescription type) { }

	public void Add(Collider collider, PingMarkerInfo info) { }

	public void Add(Collider collider, PingMarkTypeDescription type) { }

	public void Remove(ITargetObject targetObject) { }

	public void Remove(Collider collider) { }

	public bool TryGet(Collider collider, out PingMarkerInfo result) { }

}

