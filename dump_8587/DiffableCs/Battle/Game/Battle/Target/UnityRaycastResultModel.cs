namespace Game.Battle.Target;

public class UnityRaycastResultModel
{
	public readonly RaycastHit[] RaycastHitResults; //Field offset: 0x10
	public readonly TargetHitResult[] TargetHitResults; //Field offset: 0x18
	public readonly ITargetObject[] FoundTargetObject; //Field offset: 0x20
	public readonly ITargetProvider[] FoundTargetProvider; //Field offset: 0x28
	public readonly UnityRaycastTargetOptions[] Options; //Field offset: 0x30
	public int Size; //Field offset: 0x38

	public UnityRaycastResultModel() { }

}

