namespace Game.Battle.Confiscation;

public class ConfiscationNotificationModelUpdater : IUpdater
{
	private const long _epsilonTime = 30000; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ConfiscationModel _confiscationModel; //Field offset: 0x18
	private readonly ConfiscationDescription _confiscationDescription; //Field offset: 0x20
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x28
	private readonly long _realmLifetimeEndTs; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38

	public ConfiscationNotificationModelUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent) { }

	public override void Update() { }

}

