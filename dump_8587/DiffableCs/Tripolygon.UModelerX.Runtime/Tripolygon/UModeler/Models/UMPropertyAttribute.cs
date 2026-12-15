namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Property (128))]
public class UMPropertyAttribute : Attribute, IUMPropertyAttribute
{
	private string name; //Field offset: 0x10
	[CompilerGenerated]
	private string <DisplayName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Comment>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <ShortcutID>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Order>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private String[] <DepenencyProperties>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <Category>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private object <DefaultValue>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <OtherKey>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <DescriptorTypeName>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private string <Key>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private bool <IsLazy>k__BackingField; //Field offset: 0x68

	public override string Category
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string Comment
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override object DefaultValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override String[] DepenencyProperties
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override Type DescriptorType
	{
		 get { } //Length: 124
		 set { } //Length: 136
	}

	public override string DescriptorTypeName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string DisplayName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override bool IsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override string Key
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string Name
	{
		 get { } //Length: 27
	}

	public override int Order
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override string OtherKey
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string ShortcutID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public UMPropertyAttribute() { }

	public UMPropertyAttribute(string name) { }

	[CompilerGenerated]
	public override string get_Category() { }

	[CompilerGenerated]
	public override string get_Comment() { }

	[CompilerGenerated]
	public override object get_DefaultValue() { }

	[CompilerGenerated]
	public override String[] get_DepenencyProperties() { }

	public override Type get_DescriptorType() { }

	[CompilerGenerated]
	public override string get_DescriptorTypeName() { }

	[CompilerGenerated]
	public override string get_DisplayName() { }

	[CompilerGenerated]
	public override bool get_IsLazy() { }

	[CompilerGenerated]
	public override string get_Key() { }

	public override string get_Name() { }

	[CompilerGenerated]
	public override int get_Order() { }

	[CompilerGenerated]
	public override string get_OtherKey() { }

	[CompilerGenerated]
	public override string get_ShortcutID() { }

	[CompilerGenerated]
	public override void set_Category(string value) { }

	[CompilerGenerated]
	public override void set_Comment(string value) { }

	[CompilerGenerated]
	public override void set_DefaultValue(object value) { }

	[CompilerGenerated]
	public override void set_DepenencyProperties(String[] value) { }

	public override void set_DescriptorType(Type value) { }

	[CompilerGenerated]
	public override void set_DescriptorTypeName(string value) { }

	[CompilerGenerated]
	public override void set_DisplayName(string value) { }

	[CompilerGenerated]
	public override void set_IsLazy(bool value) { }

	[CompilerGenerated]
	public override void set_Key(string value) { }

	[CompilerGenerated]
	public override void set_Order(int value) { }

	[CompilerGenerated]
	public override void set_OtherKey(string value) { }

	[CompilerGenerated]
	public override void set_ShortcutID(string value) { }

}

