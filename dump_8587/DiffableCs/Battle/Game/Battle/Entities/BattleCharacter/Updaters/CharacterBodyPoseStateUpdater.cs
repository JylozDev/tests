namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterBodyPoseStateUpdater : LODUpdater
{
	private readonly BattleCharacterModel _model; //Field offset: 0x18
	private readonly EnumStateElement<BodyPose> _stateGroup; //Field offset: 0x20
	private BodyPose _pose; //Field offset: 0x28

	public CharacterBodyPoseStateUpdater(BattleCharacterModel model, EnumStateElement<BodyPose> stateGroup) { }

	private BodyPose GetBodyPose() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

