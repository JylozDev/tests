namespace Game.Battle.EntityModel.Plot.Builder;

public class MethLaboratoryViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[SerializeField]
	private AssetReferenceT<GameObject> _smokeVfx; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CargoProductionWorkbenchRecipeDescription> <Identified>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <SmokeVfx>k__BackingField; //Field offset: 0x30

	public private override ILoadedContent[] Content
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

	public private IdentifiedProperty<CargoProductionWorkbenchRecipeDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ParticleSystem> SmokeVfx
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MethLaboratoryViewDescription() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CargoProductionWorkbenchRecipeDescription> get_Identified() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_SmokeVfx() { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CargoProductionWorkbenchRecipeDescription> value) { }

	[CompilerGenerated]
	private void set_SmokeVfx(PooledLoadedComponentContent<ParticleSystem> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

