namespace Game.Battle.Target;

public class UnityRaycastTargetObjectOptions : UnityTargetObjectOptions
{

	public UnityRaycastTargetObjectOptions(int entityId, LocalizedString targetName, Transform interactPosition, OptionsType byEntity, RaycastTargetOptions raycastTargetOptions, Collider[] colliders, float distance) { }

	public virtual ITargetObject Build(int entityId, TargetHintObject targetHintObject) { }

	public virtual ITargetObject Build(TargetHintObject targetHintObject) { }

}

