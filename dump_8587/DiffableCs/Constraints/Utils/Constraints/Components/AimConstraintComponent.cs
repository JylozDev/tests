namespace Utils.Constraints.Components;

public class AimConstraintComponent : ConstraintComponent
{
	[Tooltip("Ось Z в локальном пространстве объекта к которому прикреплен constraint.")]
	public Vector3 AimLocalVector; //Field offset: 0x20
	[Tooltip("Ось Y в локальном пространстве объекта к которому прикреплен constraint.")]
	public Vector3 UpLocalVector; //Field offset: 0x2C
	[Space]
	[Tooltip("Ссылка на transform объекта на основе которого определяется направление вверх для текущего constraint.")]
	public Transform UpReferenceObject; //Field offset: 0x38
	[Tooltip("Ось Y в локальном пространстве объекта на основе которого определяется направление вверх для текущего constraint.")]
	public Vector3 UpReferenceLocalVector; //Field offset: 0x40
	[Space]
	[Tooltip("Ссылка на transform объекта которому принадлежит constraint.")]
	public Transform ConstraintObject; //Field offset: 0x50
	[Tooltip("Ссылка на transform объекта в который constraint будет целиться.")]
	public Transform TargetObject; //Field offset: 0x58
	[Space]
	[Tooltip("Дополнительный поворот в локальном пространстве, который будет применен в конце вычисления constraint.")]
	public Quaternion RotationOffset; //Field offset: 0x60

	public AimConstraintComponent() { }

	protected virtual void OnValidate() { }

}

