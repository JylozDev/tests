namespace Tripolygon.UModelerX.Runtime;

[UMPropertyGroup]
public class TexturePaintChannel : INotifyPropertyChanged
{
	internal enum PixelFormat : int
	{
		RGB24 = 0,
		RGBA32 = 1,
		R8 = 2,
	}

	private readonly PropertiesObject obj; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public ChannelFormat channelFormat; //Field offset: 0x20
	public string shaderval; //Field offset: 0x28
	public ChannelMask channelmask; //Field offset: 0x30
	[SerializeField]
	private Color backgroundColor; //Field offset: 0x34
	public Texture png; //Field offset: 0x48
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private TexturePaintData <PaintData>k__BackingField; //Field offset: 0x58

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public Color BackgroundColor
	{
		 get { } //Length: 11
		 set { } //Length: 122
	}

	[UMMetadata("originalString", True)]
	[UMProperty(DisplayName = "Format", DefaultValue = ChannelFormat::RGB8 (1))]
	public ChannelFormat ChannelFormat
	{
		 get { } //Length: 4
		 set { } //Length: 111
	}

	[UMMetadata("originalString", True)]
	[UMProperty(DisplayName = "Channel", DefaultValue = ChannelMask::RGB (7))]
	public ChannelMask ChannelMask
	{
		 get { } //Length: 4
		 set { } //Length: 111
	}

	public PixelFormat format
	{
		 get { } //Length: 15
	}

	internal TexturePaintData PaintData
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	[ShaderValidationSet]
	[UMProperty(DefaultValue = "_MainTex")]
	public string ShaderVariable
	{
		 get { } //Length: 5
		 set { } //Length: 112
	}

	internal String[] ShaderVariables
	{
		internal get { } //Length: 714
	}

	public TexturePaintChannel() { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public static Color DefaultBackgroundColor(string channel) { }

	public static ChannelFormat DefaultChannel(string channel) { }

	public Color get_BackgroundColor() { }

	public ChannelFormat get_ChannelFormat() { }

	public ChannelMask get_ChannelMask() { }

	public PixelFormat get_format() { }

	[CompilerGenerated]
	internal TexturePaintData get_PaintData() { }

	public string get_ShaderVariable() { }

	internal String[] get_ShaderVariables() { }

	protected void InvokePropertyChangedEvent(string propertyName) { }

	public static bool IsColorChannel(string channel) { }

	protected override void OnPropertyChanged(PropertyChangedEventArgs e) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public void set_BackgroundColor(Color value) { }

	public void set_ChannelFormat(ChannelFormat value) { }

	public void set_ChannelMask(ChannelMask value) { }

	[CompilerGenerated]
	internal void set_PaintData(TexturePaintData value) { }

	public void set_ShaderVariable(string value) { }

}

