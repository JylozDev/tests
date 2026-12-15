namespace Game.Battle.Entities.CollectionTable;

public class CollectionTableUpgradeSlotViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CollectionTableUpgradeSlotDescription> <Identified>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Text <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <SlotView>k__BackingField; //Field offset: 0x28

	public private Text Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<CollectionTableUpgradeSlotDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuilderSlotViewDescription SlotView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CollectionTableUpgradeSlotViewDescription() { }

	[CompilerGenerated]
	public Text get_Description() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CollectionTableUpgradeSlotDescription> get_Identified() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_SlotView() { }

	[CompilerGenerated]
	private void set_Description(Text value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CollectionTableUpgradeSlotDescription> value) { }

	[CompilerGenerated]
	private void set_SlotView(BuilderSlotViewDescription value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

