namespace Game;

[DisplayStringFormat("{IgnoreButton}+{button}")]
public class ButtonWithIgnoreButtonModifier : InputBindingComposite<Single>
{
	[InputControl(layout = "Button")]
	public int modifier; //Field offset: 0x10
	[InputControl(layout = "Button")]
	public int button; //Field offset: 0x14

	private static ButtonWithIgnoreButtonModifier() { }

	public ButtonWithIgnoreButtonModifier() { }

	public virtual float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void Init() { }

	private bool ModifierIsPressed(ref InputBindingCompositeContext context) { }

	public virtual float ReadValue(ref InputBindingCompositeContext context) { }

	public static void TryRegisterBindingComposite() { }

}

