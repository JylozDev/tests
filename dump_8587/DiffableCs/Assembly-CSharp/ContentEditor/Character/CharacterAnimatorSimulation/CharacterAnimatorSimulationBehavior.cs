namespace ContentEditor.Character.CharacterAnimatorSimulation;

public abstract class CharacterAnimatorSimulationBehavior : MonoBehaviour
{

	public abstract string BehaviorName
	{
		 get { } //Length: 0
	}

	protected CharacterAnimatorSimulationBehavior() { }

	public abstract IEnumerator Execute(CharacterAnimatorSimulationController controller) { }

	public abstract string get_BehaviorName() { }

}

