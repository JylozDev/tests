namespace Models.Data;

public class WeaponSkinsData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ReadOnlyEnum<WeaponSkinDescription> weaponSkinDescriptions; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal IPrimitiveData<WeaponSkinDescription> <.ctor>b__0(WeaponBaseDescription _) { }

	}

	[CompilerGenerated]
	private readonly ReferenceMapData<WeaponBaseDescription, IPrimitiveData`1<WeaponSkinDescription>> <SelectedSkins>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SetData<WeaponSkinDescription> <OwnedSkins>k__BackingField; //Field offset: 0x28

	public SetData<WeaponSkinDescription> OwnedSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<WeaponBaseDescription, IPrimitiveData`1<WeaponSkinDescription>> SelectedSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponSkinsData() { }

	[CompilerGenerated]
	public SetData<WeaponSkinDescription> get_OwnedSkins() { }

	[CompilerGenerated]
	public ReferenceMapData<WeaponBaseDescription, IPrimitiveData`1<WeaponSkinDescription>> get_SelectedSkins() { }

}

