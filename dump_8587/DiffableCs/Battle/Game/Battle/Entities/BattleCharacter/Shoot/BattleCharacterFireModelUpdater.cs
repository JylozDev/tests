namespace Game.Battle.Entities.BattleCharacter.Shoot;

public class BattleCharacterFireModelUpdater : IUpdater
{
	private readonly CharacterFireModel _characterFireModel; //Field offset: 0x10
	private readonly TimeModel _timeModel; //Field offset: 0x18
	private readonly FireModel _fireModel; //Field offset: 0x20
	private readonly ShotResultModel _shotResultModel; //Field offset: 0x28
	private long _tickIndex; //Field offset: 0x30

	public BattleCharacterFireModelUpdater(CharacterFireModel characterFireModel, TimeModel timeModel, FireModel fireModel, ShotResultModel shotResultModel) { }

	public override void Update() { }

}

