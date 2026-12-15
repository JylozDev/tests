namespace Inputs;

[DisplayStringFormat("{Modifier}+{up}/{left}/{down}/{right}")]
public class Vector2WithModifier : InputBindingComposite<Vector2>
{
	internal enum Mode : int
	{
		Analog = 2,
		DigitalNormalized = 0,
		Digital = 1,
	}

	[InputControl(layout = "Button")]
	public int Modifier; //Field offset: 0x10
	[InputControl(layout = "Axis")]
	public int up; //Field offset: 0x14
	[InputControl(layout = "Axis")]
	public int down; //Field offset: 0x18
	[InputControl(layout = "Axis")]
	public int left; //Field offset: 0x1C
	[InputControl(layout = "Axis")]
	public int right; //Field offset: 0x20
	public Mode _mode; //Field offset: 0x24

	private static Vector2WithModifier() { }

	public Vector2WithModifier() { }

	public virtual float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void Init() { }

	public virtual Vector2 ReadValue(ref InputBindingCompositeContext context) { }

}

