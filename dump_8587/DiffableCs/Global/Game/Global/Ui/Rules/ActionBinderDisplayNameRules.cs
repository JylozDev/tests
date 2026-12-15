namespace Game.Global.UI.Rules;

public static class ActionBinderDisplayNameRules
{
	private const string _virtualActions = "<VirtualActions>"; //Field offset: 0x0
	public const string EmptyBind = "<VirtualActions>/Empty"; //Field offset: 0x0
	private const HumanReadableStringOptions _humanReadableOptions = 6; //Field offset: 0x0
	public static readonly HashSet<InputAction> IsHoldActions; //Field offset: 0x0
	private static readonly Dictionary<String, String> _displayNameCache; //Field offset: 0x8
	private static readonly Dictionary<String, String> _nameMapper; //Field offset: 0x10

	private static ActionBinderDisplayNameRules() { }

	public static bool ContainsVirtualActions(string bindingName) { }

	public static string GetHumanReadableBindingName(InputBinding binding) { }

	public static void InitHoldMap(InputActions inputActions) { }

	public static void WarmUpDisplayNames(InputActionAsset actionAsset) { }

}

