namespace Game.Battle.Equipment.Weapon;

public class BattleWeaponSkinModificationDescription
{
	internal class MaterialReference : ISerializationCallbackReceiver, ILoadedContentScope
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<AssetReference, NotInstantiateLoadedContent`1<Material>> <>9__9_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal NotInstantiateLoadedContent<Material> <OnAfterDeserialize>b__9_0(AssetReference x) { }

		}

		[SerializeField]
		private AssetReference[] _materialReferences; //Field offset: 0x10
		[CompilerGenerated]
		private readonly List<NotInstantiateLoadedContent`1<Material>> <Materials>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x20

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

		public MaterialReference() { }

		[CompilerGenerated]
		public override ILoadedContent[] get_Content() { }

		[CompilerGenerated]
		public List<NotInstantiateLoadedContent`1<Material>> get_Materials() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		[CompilerGenerated]
		private void set_Content(ILoadedContent[] value) { }

	}

	internal class ModelReference : ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference _weaponReference; //Field offset: 0x10
		[CompilerGenerated]
		private PooledLoadedComponentContent<CharacterWeaponView> <Weapon>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly ILoadedContent[] <Content>k__BackingField; //Field offset: 0x20

		public override ILoadedContent[] Content
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public private PooledLoadedComponentContent<CharacterWeaponView> Weapon
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public ModelReference() { }

		[CompilerGenerated]
		public override ILoadedContent[] get_Content() { }

		[CompilerGenerated]
		public PooledLoadedComponentContent<CharacterWeaponView> get_Weapon() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		[CompilerGenerated]
		private void set_Weapon(PooledLoadedComponentContent<CharacterWeaponView> value) { }

	}

	[HideInInspector]
	[SerializeField]
	public string Id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private ModelReference <ModelContent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private MaterialReference <MaterialContent>k__BackingField; //Field offset: 0x20

	public private MaterialReference MaterialContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ModelReference ModelContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattleWeaponSkinModificationDescription() { }

	[CompilerGenerated]
	public MaterialReference get_MaterialContent() { }

	[CompilerGenerated]
	public ModelReference get_ModelContent() { }

	[CompilerGenerated]
	private void set_MaterialContent(MaterialReference value) { }

	[CompilerGenerated]
	private void set_ModelContent(ModelReference value) { }

}

