namespace Game.Battle.Equipment.Weapon;

public class BattleWeaponSkinViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<WeaponSkinDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private BattleWeaponSkinModificationDescription[] _weapons; //Field offset: 0x18
	private Dictionary<WeaponDescription, BattleWeaponSkinModificationDescription> _weaponsDict; //Field offset: 0x20
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<WeaponDescription, BattleWeaponSkinModificationDescription> <Weapons>k__BackingField; //Field offset: 0x28

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<WeaponSkinDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionaryNonAlloc<WeaponDescription, BattleWeaponSkinModificationDescription> Weapons
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattleWeaponSkinViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<WeaponSkinDescription> get_Identified() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<WeaponDescription, BattleWeaponSkinModificationDescription> get_Weapons() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<WeaponSkinDescription> value) { }

	[CompilerGenerated]
	private void set_Weapons(ReadOnlyDictionaryNonAlloc<WeaponDescription, BattleWeaponSkinModificationDescription> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

