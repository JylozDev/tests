namespace Game.Battle.EntityModel.FirstAidCabinet;

public class FirstAidCabinetViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<FirstAidCabinetDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReference _view; //Field offset: 0x18
	[CompilerGenerated]
	private PooledLoadedComponentContent<FirstAidCabinetView> <View>k__BackingField; //Field offset: 0x20

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<FirstAidCabinetDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<FirstAidCabinetView> View
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public FirstAidCabinetViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<FirstAidCabinetDescription> get_Identified() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<FirstAidCabinetView> get_View() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<FirstAidCabinetDescription> value) { }

	[CompilerGenerated]
	private void set_View(PooledLoadedComponentContent<FirstAidCabinetView> value) { }

}

