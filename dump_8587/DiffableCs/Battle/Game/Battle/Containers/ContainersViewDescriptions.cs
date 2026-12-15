namespace Game.Battle.Containers;

public class ContainersViewDescriptions : ViewDescriptions<ContainerDescription, ContainerViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenContainerLoot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <LockContainer>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Event <DrillContainer>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Event <TakeOffDrill>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private AssetReference _drill; //Field offset: 0x48
	[CompilerGenerated]
	private PooledLoadedComponentContent<ContainerDrillView> <DrillView>k__BackingField; //Field offset: 0x50

	public private Event DrillContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ContainerDrillView> DrillView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event LockContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenContainerLoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event TakeOffDrill
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ContainersViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public Event get_DrillContainer() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ContainerDrillView> get_DrillView() { }

	[CompilerGenerated]
	public Event get_LockContainer() { }

	[CompilerGenerated]
	public Event get_OpenContainerLoot() { }

	[CompilerGenerated]
	public Event get_TakeOffDrill() { }

	[CompilerGenerated]
	private void set_DrillContainer(Event value) { }

	[CompilerGenerated]
	private void set_DrillView(PooledLoadedComponentContent<ContainerDrillView> value) { }

	[CompilerGenerated]
	private void set_LockContainer(Event value) { }

	[CompilerGenerated]
	private void set_OpenContainerLoot(Event value) { }

	[CompilerGenerated]
	private void set_TakeOffDrill(Event value) { }

}

