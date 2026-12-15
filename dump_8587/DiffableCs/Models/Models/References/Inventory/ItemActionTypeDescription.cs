namespace Models.References.Inventory;

public class ItemActionTypeDescription : EnumItem
{
	private static readonly Enum<ItemActionTypeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly ItemActionTypeDescription <Use>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly ItemActionTypeDescription <UseAutoRepeat>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly ItemActionTypeDescription <ThrowHold>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly ItemActionTypeDescription <Throw>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly ItemActionTypeDescription <ResetThrow>k__BackingField; //Field offset: 0x28

	public static ReadOnlyEnum<ItemActionTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	public bool IsThrowAction
	{
		 get { } //Length: 312
	}

	public bool IsUseAction
	{
		 get { } //Length: 232
	}

	public static ItemActionTypeDescription ResetThrow
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ItemActionTypeDescription Throw
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ItemActionTypeDescription ThrowHold
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ItemActionTypeDescription Use
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ItemActionTypeDescription UseAutoRepeat
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static ItemActionTypeDescription() { }

	private ItemActionTypeDescription(string id) { }

	public static ReadOnlyEnum<ItemActionTypeDescription> get_Enum() { }

	public bool get_IsThrowAction() { }

	public bool get_IsUseAction() { }

	[CompilerGenerated]
	public static ItemActionTypeDescription get_ResetThrow() { }

	[CompilerGenerated]
	public static ItemActionTypeDescription get_Throw() { }

	[CompilerGenerated]
	public static ItemActionTypeDescription get_ThrowHold() { }

	[CompilerGenerated]
	public static ItemActionTypeDescription get_Use() { }

	[CompilerGenerated]
	public static ItemActionTypeDescription get_UseAutoRepeat() { }

}

