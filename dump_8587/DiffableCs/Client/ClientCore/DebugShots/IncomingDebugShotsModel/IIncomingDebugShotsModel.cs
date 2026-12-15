namespace ClientCore.DebugShots.IncomingDebugShotsModel;

public interface IIncomingDebugShotsModel
{

	public void Add(ShotDebugInfo shotDebugInfo) { }

	public void Clear() { }

	public IEnumerable<ShotDebugInfo> Get() { }

}

