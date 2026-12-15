namespace Utils.Constraints.Components;

public class PositionConstraintComponent : ConstraintComponent
{
	[Space]
	[Tooltip("Ссылка на transform объекта которому принадлежит constraint.")]
	public Transform ConstraintObject; //Field offset: 0x20
	[Tooltip("Ссылка на transform объекта к которому constraint будет стремиться.")]
	public Transform TargetObject; //Field offset: 0x28
	[Space]
	[Tooltip("Дополнительное смещение в локальном пространстве, которое будет применено в конце вычисления constraint.")]
	public Vector3 PositionOffset; //Field offset: 0x30

	public PositionConstraintComponent() { }

	protected virtual void OnValidate() { }

}

