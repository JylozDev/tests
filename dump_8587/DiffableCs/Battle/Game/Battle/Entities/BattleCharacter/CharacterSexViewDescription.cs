namespace Game.Battle.Entities.BattleCharacter;

public class CharacterSexViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CharacterSexDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReference _characterView; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Switch <Gender>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private PooledLoadedComponentContent<BattleCharacterEntityView> <CharacterView>k__BackingField; //Field offset: 0x28

	public private PooledLoadedComponentContent<BattleCharacterEntityView> CharacterView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Switch Gender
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

	public private IdentifiedProperty<CharacterSexDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterSexViewDescription() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<BattleCharacterEntityView> get_CharacterView() { }

	[CompilerGenerated]
	public Switch get_Gender() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterSexDescription> get_Identified() { }

	[CompilerGenerated]
	private void set_CharacterView(PooledLoadedComponentContent<BattleCharacterEntityView> value) { }

	[CompilerGenerated]
	private void set_Gender(Switch value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CharacterSexDescription> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

