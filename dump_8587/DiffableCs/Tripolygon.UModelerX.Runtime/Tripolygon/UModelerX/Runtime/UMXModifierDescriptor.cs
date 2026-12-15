namespace Tripolygon.UModelerX.Runtime;

public class UMXModifierDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<Type> <.cctor>b__4_0(Assembly assembly) { }

		internal <>f__AnonymousType3<Assembly, Type> <.cctor>b__4_1(Assembly assembly, Type type) { }

		internal bool <.cctor>b__4_2(<>f__AnonymousType3<Assembly, Type> <>h__TransparentIdentifier0) { }

		internal <>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, UMXModifierAttribute> <.cctor>b__4_3(<>f__AnonymousType3<Assembly, Type> <>h__TransparentIdentifier0) { }

		internal bool <.cctor>b__4_4(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, UMXModifierAttribute> <>h__TransparentIdentifier1) { }

		internal <>f__AnonymousType5<Type, UMXModifierAttribute> <.cctor>b__4_5(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, UMXModifierAttribute> <>h__TransparentIdentifier1) { }

	}

	private static readonly Dictionary<Type, UMXModifierDescriptor> descriptorByType; //Field offset: 0x0
	private static readonly Dictionary<String, UMXModifierDescriptor> descriptorByName; //Field offset: 0x8
	private static UMXModifierDescriptor[] descriptors; //Field offset: 0x10
	private readonly UMXModifierAttribute attribute; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Type <ModifierType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Group>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <Priority>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <DisplayName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Description>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <DocumentUrl>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <IsBrowsable>k__BackingField; //Field offset: 0x50

	public override string Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override string DisplayName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override string DocumentUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override string Group
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsBrowsable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Type ModifierType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int Priority
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	private static UMXModifierDescriptor() { }

	public UMXModifierDescriptor(UMXModifierAttribute attribute, Type modifierType) { }

	private static UMXModifierDescriptor CreateDescriptor(UMXModifierAttribute attribute, Type modifierType) { }

	internal static UMXModifier CreateInstance(string modifierTypeName, UModelerXEditableMesh modelerMesh) { }

	public static UMXModifier CreateInstance(Type modifierType, UModelerXEditableMesh modelerMesh) { }

	public UMXModifier CreateInstance(UModelerXEditableMesh modelerMesh) { }

	public UMXModifier DeserializeInstance(UModelerXEditableMesh modelerMesh) { }

	[CompilerGenerated]
	public override string get_Description() { }

	[CompilerGenerated]
	public override string get_DisplayName() { }

	[CompilerGenerated]
	public override string get_DocumentUrl() { }

	[CompilerGenerated]
	public override string get_Group() { }

	[CompilerGenerated]
	public override bool get_IsBrowsable() { }

	[CompilerGenerated]
	public Type get_ModifierType() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public override int get_Priority() { }

	public static UMXModifierDescriptor GetDescriptor(string modifierTypeName) { }

	public static UMXModifierDescriptor GetDescriptor(UMXModifier modifier) { }

	public static UMXModifierDescriptor GetDescriptor(Type modifierType) { }

	public static UMXModifierDescriptor[] GetDescriptors() { }

	private static string ToModifierName(string modifierTypeName) { }

}

