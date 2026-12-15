namespace Game.Battle.Entities.Player.Talks.Updaters;

public class TalkGraphNodeUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly TalkInternalModel _model; //Field offset: 0x20
	private readonly List<NpcContextNode> _npcNodesFilter; //Field offset: 0x28

	internal TalkGraphNodeUpdater(GlobalModel globalModel, BattleModel battleModel, TalkInternalModel model) { }

	private bool GetBoolInputValue(RuntimeNode node) { }

	private bool GetConditionResult(RuntimeNode node) { }

	private ValueData GetCustomInputValue(RuntimeNode node) { }

	private static Exception GetInvalidCast(RuntimeNode node) { }

	private bool GetResult(BooleanNode node) { }

	private bool GetResult(ComparerNode node) { }

	private ValueData GetResult(PlayerRefNode node) { }

	private bool GetResult(RangeNode node) { }

	private void TryAdd(NpcContextNode node) { }

	public override void Update() { }

}

