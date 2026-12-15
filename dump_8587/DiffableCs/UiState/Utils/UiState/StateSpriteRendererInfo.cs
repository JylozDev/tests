namespace Utils.UiState;

public class StateSpriteRendererInfo : StateInfo<SpriteRenderer>
{
	[SerializeField]
	private Sprite _sprite; //Field offset: 0x18
	[SerializeField]
	private Color _color; //Field offset: 0x20

	public StateSpriteRendererInfo() { }

	public virtual void Apply(SpriteRenderer target) { }

	public virtual void Take(SpriteRenderer target) { }

}

