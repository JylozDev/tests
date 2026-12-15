namespace Game.Battle.Car;

public class CarCameraSettings
{
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Трясти ли камеру при ударе")]
	private bool <HasShake>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Пружинить ли камеру при ударе")]
	private bool <HasSpring>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Жесткость эффекта резинки камеры при столкновении. По Оси Time - отдаление камеры от значения в состоянии покоя (натяжение), по оси Value - сила возврата в состояние покоя")]
	private AnimationCurve <StiffnessCurve>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Коэффициент затухания силы резинки")]
	private float <SpringFading>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Коэфициент натяжения резинки на земле")]
	private float <SpringsStartImpulseMultiply>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Модификатор для расчета вертикального натяжения резинки")]
	private float <SpringVerticalMultiplier>k__BackingField; //Field offset: 0x28

	public private bool HasShake
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool HasSpring
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float SpringFading
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SpringsStartImpulseMultiply
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SpringVerticalMultiplier
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private AnimationCurve StiffnessCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CarCameraSettings() { }

	[CompilerGenerated]
	public bool get_HasShake() { }

	[CompilerGenerated]
	public bool get_HasSpring() { }

	[CompilerGenerated]
	public float get_SpringFading() { }

	[CompilerGenerated]
	public float get_SpringsStartImpulseMultiply() { }

	[CompilerGenerated]
	public float get_SpringVerticalMultiplier() { }

	[CompilerGenerated]
	public AnimationCurve get_StiffnessCurve() { }

	[CompilerGenerated]
	private void set_HasShake(bool value) { }

	[CompilerGenerated]
	private void set_HasSpring(bool value) { }

	[CompilerGenerated]
	private void set_SpringFading(float value) { }

	[CompilerGenerated]
	private void set_SpringsStartImpulseMultiply(float value) { }

	[CompilerGenerated]
	private void set_SpringVerticalMultiplier(float value) { }

	[CompilerGenerated]
	private void set_StiffnessCurve(AnimationCurve value) { }

}

