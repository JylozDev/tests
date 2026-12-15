namespace System.Text.Json;

[IsReadOnly]
public struct JsonReaderState
{
	internal readonly long _lineNumber; //Field offset: 0x0
	internal readonly long _bytePositionInLine; //Field offset: 0x8
	internal readonly bool _inObject; //Field offset: 0x10
	internal readonly bool _isNotPrimitive; //Field offset: 0x11
	internal readonly bool _valueIsEscaped; //Field offset: 0x12
	internal readonly bool _trailingCommaBeforeComment; //Field offset: 0x13
	internal readonly JsonTokenType _tokenType; //Field offset: 0x14
	internal readonly JsonTokenType _previousTokenType; //Field offset: 0x15
	internal readonly JsonReaderOptions _readerOptions; //Field offset: 0x18
	internal readonly BitStack _bitStack; //Field offset: 0x20

	public JsonReaderOptions Options
	{
		 get { } //Length: 5
	}

	public JsonReaderState(JsonReaderOptions options = null) { }

	internal JsonReaderState(long lineNumber, long bytePositionInLine, bool inObject, bool isNotPrimitive, bool valueIsEscaped, bool trailingCommaBeforeComment, JsonTokenType tokenType, JsonTokenType previousTokenType, JsonReaderOptions readerOptions, BitStack bitStack) { }

	public JsonReaderOptions get_Options() { }

}

