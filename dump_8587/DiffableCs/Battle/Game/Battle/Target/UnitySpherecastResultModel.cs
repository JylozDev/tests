namespace Game.Battle.Target;

public class UnitySpherecastResultModel
{
	public readonly RaycastHit[] RaycastHitResults; //Field offset: 0x10
	public readonly TargetHitResult[] TargetHitResults; //Field offset: 0x18
	public int Size; //Field offset: 0x20

	public UnitySpherecastResultModel() { }

}

