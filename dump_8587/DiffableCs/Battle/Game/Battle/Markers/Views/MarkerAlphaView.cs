namespace Game.Battle.Markers.Views;

public abstract class MarkerAlphaView : MonoBehaviour
{
	[SerializeField]
	[Tooltip("Нужно ли учесть начальную настройку Alpha из редактора. Так, например, элемент с Alpha = 0.5 из редактора будет иметь это значение при установке Alpha = 1 из кода.")]
	protected bool _isInitialAlphaConsidered; //Field offset: 0x20
	[CompilerGenerated]
	private float <Alpha>k__BackingField; //Field offset: 0x24

	public float Alpha
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	protected MarkerAlphaView() { }

	[CompilerGenerated]
	public float get_Alpha() { }

	[CompilerGenerated]
	protected void set_Alpha(float value) { }

	public abstract void SetAlpha(float value) { }

}

