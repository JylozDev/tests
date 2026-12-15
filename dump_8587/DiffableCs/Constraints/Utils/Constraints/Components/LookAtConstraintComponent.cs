namespace Utils.Constraints.Components;

public class LookAtConstraintComponent : ConstraintComponent
{
	[Space]
	[Tooltip("Ссылка на transform объекта которому принадлежит constraint.")]
	public Transform ConstraintObject; //Field offset: 0x20
	[Tooltip("Ссылка на transform объекта в который constraint будет целиться.")]
	public Transform TargetObject; //Field offset: 0x28
	[Space]
	[Tooltip("Дополнительный поворот в локальном пространстве, который будет применен в конце вычисления constraint.")]
	public Quaternion RotationOffset; //Field offset: 0x30

	public LookAtConstraintComponent() { }

	protected virtual void OnValidate() { }

}

