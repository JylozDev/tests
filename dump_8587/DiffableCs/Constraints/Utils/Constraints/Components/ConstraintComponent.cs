namespace Utils.Constraints.Components;

public abstract class ConstraintComponent : MonoBehaviour
{

	protected ConstraintComponent() { }

	protected abstract void OnValidate() { }

}

