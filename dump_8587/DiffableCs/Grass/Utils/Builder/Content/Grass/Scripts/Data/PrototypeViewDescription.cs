namespace Utils.Builder.Content.Grass.Scripts.Data;

[CreateAssetMenu(fileName = "PrototypesViewDescription", menuName = "ScriptableObjects/Prototypes/PrototypesViewDescription")]
public class PrototypeViewDescription : ScriptableObject
{
	public List<InstancedPrototypeLod> Lods; //Field offset: 0x18
	[Tooltip("Если флаг не стоит, то инстансы будут всегда направлены вверх. Если стоит флаг, то инстансы направлены по нормали террейна")]
	public bool RotateByTerrainNormal; //Field offset: 0x20
	[Tooltip("Регулирует скейл травы во время ее запекания в текстуру травы отображающуюся поверх террейна. Маленькой траве стоит делать скейл больше.")]
	public float ScaleDuringGrassOnTerrainTextureBaking; //Field offset: 0x24

	public PrototypeViewDescription() { }

	public Bounds GetBounds() { }

	private bool IsLodsValid(List<InstancedPrototypeLod> lods) { }

	public bool IsValid() { }

}

