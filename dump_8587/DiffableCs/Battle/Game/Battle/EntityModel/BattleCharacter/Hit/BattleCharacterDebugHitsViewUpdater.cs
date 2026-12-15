namespace Game.Battle.EntityModel.BattleCharacter.Hit;

public class BattleCharacterDebugHitsViewUpdater : IUpdater
{
	private readonly Vector3 _markerSize; //Field offset: 0x10
	private readonly BattleCharacterHitsModel _hitsModel; //Field offset: 0x20
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x28
	private readonly ArrestTargetModel _arrestTargetModel; //Field offset: 0x30

	public BattleCharacterDebugHitsViewUpdater(BattleCharacterHitsModel hitsModel, IBattleCharacterStateModel stateModel, ArrestTargetModel arrestTargetModel) { }

	public override void Update() { }

}

