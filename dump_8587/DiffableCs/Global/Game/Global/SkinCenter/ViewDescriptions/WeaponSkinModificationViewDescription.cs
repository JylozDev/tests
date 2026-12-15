namespace Game.Global.SkinCenter.ViewDescriptions;

public class WeaponSkinModificationViewDescription : ISerializationCallbackReceiver, ILoadedContentScope
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<AssetReference, NotInstantiateLoadedContent`1<Material>> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal NotInstantiateLoadedContent<Material> <OnAfterDeserialize>b__15_0(AssetReference x) { }

	}

	[HideInInspector]
	[SerializeField]
	public string Id; //Field offset: 0x10
	[SerializeField]
	private AssetReference _weaponReference; //Field offset: 0x18
	[SerializeField]
	private AssetReference[] _materialReferences; //Field offset: 0x20
	[CompilerGenerated]
	private readonly List<NotInstantiateLoadedContent`1<Material>> <Materials>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private LoadedComponentContent<WeaponMaterialView> <Weapon>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x38

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public List<NotInstantiateLoadedContent`1<Material>> Materials
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private LoadedComponentContent<WeaponMaterialView> Weapon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public WeaponSkinModificationViewDescription() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public List<NotInstantiateLoadedContent`1<Material>> get_Materials() { }

	[CompilerGenerated]
	public LoadedComponentContent<WeaponMaterialView> get_Weapon() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_Weapon(LoadedComponentContent<WeaponMaterialView> value) { }

}

