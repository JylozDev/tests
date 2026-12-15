namespace Game.Battle.Entities.BattleCharacter.MeleeAttack;

public class SpineAdaptationManualBehavior : ManualBehaviour
{
	[SerializeField]
	private Transform _root; //Field offset: 0x20
	[SerializeField]
	private Transform _boneTarget; //Field offset: 0x28
	[SerializeField]
	private Transform _boneEdge; //Field offset: 0x30
	[CompilerGenerated]
	private float <AnimationWeight>k__BackingField; //Field offset: 0x38
	private Quaternion _edgeOverrideRotation; //Field offset: 0x3C

	public float AnimationWeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public SpineAdaptationManualBehavior() { }

	[CompilerGenerated]
	public float get_AnimationWeight() { }

	public virtual void ManualUpdate() { }

	[CompilerGenerated]
	public void set_AnimationWeight(float value) { }

	public void SetOverrideRotation(Quaternion edgeOverrideRotation) { }

}

