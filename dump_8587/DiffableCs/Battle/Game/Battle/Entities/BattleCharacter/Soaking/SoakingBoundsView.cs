namespace Game.Battle.Entities.BattleCharacter.Soaking;

public class SoakingBoundsView
{
	[SerializeField]
	private SphereCollider[] _bodyBoundaryReferenceColliders; //Field offset: 0x10
	[SerializeField]
	private SphereCollider _headBoundaryReferenceCollider; //Field offset: 0x18

	public SoakingBoundsView() { }

	public Bounds CalculateBodyBounds() { }

	public Bounds CalculateHeadBounds() { }

}

