namespace Game.Battle.EntityModel.BattleCharacter.Weapon;

public class CharacterWeaponMagazineView : MonoBehaviour, IWeightedImpact
{
	[SerializeField]
	[Tooltip("Will be set from code when new weapon is instantiated in hands")]
	private Transform _magazine; //Field offset: 0x20
	[SerializeField]
	private Transform _magazineBone; //Field offset: 0x28
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <Weight>k__BackingField; //Field offset: 0x30
	private Vector3 _originalPosition; //Field offset: 0x34
	private Quaternion _originalRotation; //Field offset: 0x40
	private bool _hasMagazine; //Field offset: 0x50

	public override float Weight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public CharacterWeaponMagazineView() { }

	[CompilerGenerated]
	public override float get_Weight() { }

	private void LateUpdate() { }

	[CompilerGenerated]
	public override void set_Weight(float value) { }

	public void SetMagazine(Transform magazine) { }

	public void UnsetMagazine() { }

}

