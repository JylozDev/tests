namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl;

public interface ICharacterHeadManualControlRule
{

	public void Update(Transform boneTransform, Quaternion constraintRotation, Quaternion lookRotation, float weight) { }

}

