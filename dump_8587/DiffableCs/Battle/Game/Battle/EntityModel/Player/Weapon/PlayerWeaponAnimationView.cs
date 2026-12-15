namespace Game.Battle.EntityModel.Player.Weapon;

public class PlayerWeaponAnimationView : MonoBehaviour, IVelocityAnimationView
{
	[SerializeField]
	private Animator _animator; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private float <VelocityChangeSpeed>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private float <VelocityChangeAcceleration>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	private float <VelocitySmoothTime>k__BackingField; //Field offset: 0x30

	public private override float VelocityChangeAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override float VelocityChangeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override float VelocitySmoothTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public PlayerWeaponAnimationView() { }

	public override void ApplyVelocity(float speed, float vx, float vy) { }

	[CompilerGenerated]
	public override float get_VelocityChangeAcceleration() { }

	[CompilerGenerated]
	public override float get_VelocityChangeSpeed() { }

	[CompilerGenerated]
	public override float get_VelocitySmoothTime() { }

	[CompilerGenerated]
	private void set_VelocityChangeAcceleration(float value) { }

	[CompilerGenerated]
	private void set_VelocityChangeSpeed(float value) { }

	[CompilerGenerated]
	private void set_VelocitySmoothTime(float value) { }

	public void SetAimY(float aimY) { }

	public void SetController(RuntimeAnimatorController controller) { }

	public void SetEnabled(bool isEnabled) { }

	public void SetFiring(bool isFiring) { }

}

