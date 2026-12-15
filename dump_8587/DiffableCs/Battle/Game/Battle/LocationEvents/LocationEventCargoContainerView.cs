namespace Game.Battle.LocationEvents;

public class LocationEventCargoContainerView : MonoBehaviour
{
	private enum ContainerState : int
	{
		InActive = 0,
		CanLooting = 1,
		Looted = 2,
	}

	[SerializeField]
	[Tooltip("Группа для переключения состояния объекта. InActive (index = 0) - ивента не запущен, CanLooting (index = 1) - ивент запущен, можно лутать, Looted (index = 2) - груз залутан")]
	private StateGroup _stateGroup; //Field offset: 0x20

	public StateGroup CargoContainerStateGroup
	{
		 get { } //Length: 5
	}

	public LocationEventCargoContainerView() { }

	public StateGroup get_CargoContainerStateGroup() { }

}

