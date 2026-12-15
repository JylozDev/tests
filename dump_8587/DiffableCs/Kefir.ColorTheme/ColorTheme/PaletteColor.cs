namespace ColorTheme;

public class PaletteColor : ISerializationCallbackReceiver, IEquatable<PaletteColor>
{
	[SerializeField]
	public string Guid; //Field offset: 0x10
	[SerializeField]
	public Color OriginalColor; //Field offset: 0x18
	[SerializeField]
	public bool IsColorsDifferent; //Field offset: 0x28
	[SerializeField]
	public float Alpha; //Field offset: 0x2C
	[SerializeField]
	public bool IsOverrideAlpha; //Field offset: 0x30
	private Nullable<Color> _cachedColor; //Field offset: 0x34

	public Color Color
	{
		 get { } //Length: 552
	}

	public PaletteColor() { }

	public void ClearCache() { }

	public override bool Equals(PaletteColor other) { }

	public virtual bool Equals(object obj) { }

	public Color get_Color() { }

	public virtual int GetHashCode() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public string ToHtmlStringRGBA() { }

}

