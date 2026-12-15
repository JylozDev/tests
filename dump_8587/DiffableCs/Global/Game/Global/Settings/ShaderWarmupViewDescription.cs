namespace Game.Global.Settings;

public class ShaderWarmupViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<ShaderWarmupCombinationDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReferenceT<ShaderVariantCollection> _collection; //Field offset: 0x18
	[CompilerGenerated]
	private ShaderVariantCollectionContent <Collection>k__BackingField; //Field offset: 0x20

	public private ShaderVariantCollectionContent Collection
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

	public private IdentifiedProperty<ShaderWarmupCombinationDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ShaderWarmupViewDescription() { }

	private void CreateCollection() { }

	[CompilerGenerated]
	public ShaderVariantCollectionContent get_Collection() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<ShaderWarmupCombinationDescription> get_Identified() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Collection(ShaderVariantCollectionContent value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<ShaderWarmupCombinationDescription> value) { }

}

