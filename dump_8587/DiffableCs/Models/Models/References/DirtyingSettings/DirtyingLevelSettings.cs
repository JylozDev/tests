namespace Models.References.DirtyingSettings;

[BinarySerializable]
public class DirtyingLevelSettings : MyEnumItem
{
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<Byte, DirtySurfaceModifiers> <VehicleDirtyingModifiersBySurfaceType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<Byte, DirtySurfaceModifiers> <CharacterDirtyingModifiersBySurfaceType>k__BackingField; //Field offset: 0x28

	public IReadOnlyDictionary<Byte, DirtySurfaceModifiers> CharacterDirtyingModifiersBySurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Byte, DirtySurfaceModifiers> VehicleDirtyingModifiersBySurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DirtyingLevelSettings(string id, int index, Dictionary<Byte, DirtySurfaceModifiers> vehicleDirtyingModifiersBySurfaceType, Dictionary<Byte, DirtySurfaceModifiers> characterDirtyingModifiersBySurfaceType) { }

	[CompilerGenerated]
	public IReadOnlyDictionary<Byte, DirtySurfaceModifiers> get_CharacterDirtyingModifiersBySurfaceType() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<Byte, DirtySurfaceModifiers> get_VehicleDirtyingModifiersBySurfaceType() { }

}

