namespace Game.Battle.EntityModel.CollectionTable;

public class CollectionTableView : MonoBehaviour, IRoomCulledView
{
	internal class CollectionTableSlotUpgradeContent
	{
		[CompilerGenerated]
		[SerializeField]
		private IdentifiedProperty<CollectionTableUpgradeSlotDescription> <Slot>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private EnumStateElement<PlotUpgradeContentState> <State>k__BackingField; //Field offset: 0x18

		public private IdentifiedProperty<CollectionTableUpgradeSlotDescription> Slot
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private EnumStateElement<PlotUpgradeContentState> State
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public CollectionTableSlotUpgradeContent() { }

		[CompilerGenerated]
		public IdentifiedProperty<CollectionTableUpgradeSlotDescription> get_Slot() { }

		[CompilerGenerated]
		public EnumStateElement<PlotUpgradeContentState> get_State() { }

		[CompilerGenerated]
		private void set_Slot(IdentifiedProperty<CollectionTableUpgradeSlotDescription> value) { }

		[CompilerGenerated]
		private void set_State(EnumStateElement<PlotUpgradeContentState> value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private List<CollectionTableSlotUpgradeContent> <SlotsUpgradeContents>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x30

	public private Transform MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<CollectionTableSlotUpgradeContent> SlotsUpgradeContents
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CollectionTableView() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public List<CollectionTableSlotUpgradeContent> get_SlotsUpgradeContents() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_SlotsUpgradeContents(List<CollectionTableSlotUpgradeContent> value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	public override void SetRoomCulled(bool value) { }

}

