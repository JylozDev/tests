namespace Game.Battle.EntityModel.Player.Aim;

public class PlayerWeaponAimStraightenerView : MonoBehaviour
{
	[SerializeField]
	private Transform _muzzleSight; //Field offset: 0x20
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <Weight>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <Parallax>k__BackingField; //Field offset: 0x2C
	private Vector3 _originalPosition; //Field offset: 0x30
	private Transform _cameraTransform; //Field offset: 0x40

	public float Parallax
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float Weight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public PlayerWeaponAimStraightenerView() { }

	[CompilerGenerated]
	public float get_Parallax() { }

	[CompilerGenerated]
	public float get_Weight() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void set_Parallax(float value) { }

	[CompilerGenerated]
	public void set_Weight(float value) { }

	public void SetCamera(Transform cameraTransform) { }

}

