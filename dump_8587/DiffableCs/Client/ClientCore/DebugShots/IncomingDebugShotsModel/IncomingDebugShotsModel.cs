namespace ClientCore.DebugShots.IncomingDebugShotsModel;

public class IncomingDebugShotsModel : IIncomingDebugShotsModel
{
	private readonly List<ShotDebugInfo> _shots; //Field offset: 0x10

	public IncomingDebugShotsModel() { }

	public override void Add(ShotDebugInfo shotDebugInfo) { }

	public override void Clear() { }

	public override IEnumerable<ShotDebugInfo> Get() { }

}

