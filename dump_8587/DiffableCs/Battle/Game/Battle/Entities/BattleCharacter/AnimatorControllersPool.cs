namespace Game.Battle.Entities.BattleCharacter;

public class AnimatorControllersPool : IDisposable
{
	private readonly Dictionary<BattleCharacterAnimatorLayerDescription, RuntimeAnimatorController> _dictionary; //Field offset: 0x10
	private readonly ObjectPool<AnimatorOverrideController> _unarmedPool; //Field offset: 0x18
	private readonly List<KeyValuePair`2<AnimationClip, AnimationClip>> _overridesBuffer; //Field offset: 0x20
	private readonly List<KeyValuePair`2<AnimationClip, AnimationClip>> _unarmedBaseOverrides; //Field offset: 0x28

	public Dictionary<BattleCharacterAnimatorLayerDescription, RuntimeAnimatorController> Controllers
	{
		 get { } //Length: 5
	}

	public AnimatorControllersPool(IReadOnlyList<AnimatorControllerReference> animatorControllers) { }

	private AnimatorOverrideController Create() { }

	public override void Dispose() { }

	public Dictionary<BattleCharacterAnimatorLayerDescription, RuntimeAnimatorController> get_Controllers() { }

	private void Release(AnimatorOverrideController controller) { }

	public void ReleaseUnarmed(AnimatorOverrideController controller) { }

	public AnimatorOverrideController TakeUnarmed() { }

}

