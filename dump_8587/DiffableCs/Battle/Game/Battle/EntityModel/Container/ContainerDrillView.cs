namespace Game.Battle.EntityModel.Container;

public class ContainerDrillView : MonoBehaviour, IComponentContent
{
	internal enum ContainerDrillState : int
	{
		Drilling = 0,
		Finished = 1,
	}

	[SerializeField]
	private EnumStateElement<ContainerDrillState> _drillingState; //Field offset: 0x20
	[SerializeField]
	private TweenGroup _drillingAnimation; //Field offset: 0x28

	public ContainerDrillView() { }

	public override void ResetOnDisposeContent() { }

	public void SetDrillingState(ContainerDrillState state) { }

}

