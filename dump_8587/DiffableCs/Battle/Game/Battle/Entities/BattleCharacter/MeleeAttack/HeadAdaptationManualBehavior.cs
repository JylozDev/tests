namespace Game.Battle.Entities.BattleCharacter.MeleeAttack;

public class HeadAdaptationManualBehavior : ManualBehaviour
{
	[SerializeField]
	private Transform _root; //Field offset: 0x20
	[SerializeField]
	private Transform _boneTarget; //Field offset: 0x28
	[CompilerGenerated]
	private float <AnimationWeight>k__BackingField; //Field offset: 0x30
	private Quaternion _edgeOverrideRotation; //Field offset: 0x34

	public float AnimationWeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public HeadAdaptationManualBehavior() { }

	[CompilerGenerated]
	public float get_AnimationWeight() { }

	public virtual void ManualUpdate() { }

	[CompilerGenerated]
	public void set_AnimationWeight(float value) { }

	public void SetOverrideRotation(Quaternion edgeOverrideRotation) { }

}

