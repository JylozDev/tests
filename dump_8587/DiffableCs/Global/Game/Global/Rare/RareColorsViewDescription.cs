namespace Game.Global.Rare;

[CreateAssetMenu(fileName = "RareColorsViewDescription", menuName = "ScriptableObjects/RareStyles/RareColorsViewDescription", order = 0)]
public class RareColorsViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private ColorByRare[] _colorsByRare; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"rareColor", "normalizedHeight"})]
	private readonly Dictionary<RarityItem, ValueTuple`2<PaletteColor, Single>> _colorsAndNormalizedHeights; //Field offset: 0x20

	public RareColorsViewDescription() { }

	public PaletteColor GetColor(RarityItem rare) { }

	public float GetNormalizedHeight(RarityItem rare) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

