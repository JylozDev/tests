namespace Game.Battle;

public class CharacterInVehiclesModel
{
	internal enum CharacterVehiclesState : int
	{
		None = 0,
		InVehicle = 1,
		OutVehicle = 2,
		GotIntoVehicle = 3,
		GotOutVehicle = 4,
	}

	public readonly Dictionary<Int32, HashSet`1<Int32>> VehicleCharacters; //Field offset: 0x10
	private readonly Dictionary<Int32, Int32> _characterVehicle; //Field offset: 0x18
	private readonly Dictionary<Int32, CharacterVehiclesState> _charactersVehicleState; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<Int32, Int32> <CharacterInVehicleIds>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly HashSet<Int32> <VehicleVisible>k__BackingField; //Field offset: 0x30

	public ReadOnlyDictionaryNonAlloc<Int32, Int32> CharacterInVehicleIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<Int32> VehicleVisible
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterInVehiclesModel() { }

	public void AddCharacterInVehicle(int characterId, int vehicleId) { }

	public void AddCharacterInVehicleState(int characterId) { }

	public void AddCharacterOutVehicleState(int characterId) { }

	public void Clear() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<Int32, Int32> get_CharacterInVehicleIds() { }

	[CompilerGenerated]
	public HashSet<Int32> get_VehicleVisible() { }

	public CharacterVehiclesState GetCharactersVehicleState(int characterId) { }

	public void RemoveCharacter(int characterId) { }

	public void RemoveCharacterVehicleState(int characterId) { }

}

