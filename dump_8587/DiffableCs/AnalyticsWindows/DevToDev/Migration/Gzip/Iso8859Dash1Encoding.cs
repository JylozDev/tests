namespace DevToDev.Migration.Gzip;

internal class Iso8859Dash1Encoding : Encoding
{

	public static int CharacterCount
	{
		 get { } //Length: 6
	}

	public virtual string WebName
	{
		 get { } //Length: 44
	}

	public Iso8859Dash1Encoding() { }

	public static int get_CharacterCount() { }

	public virtual string get_WebName() { }

	public virtual int GetByteCount(Char[] chars, int index, int count) { }

	public virtual int GetBytes(Char[] chars, int start, int count, Byte[] bytes, int byteIndex) { }

	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	public virtual int GetChars(Byte[] bytes, int start, int count, Char[] chars, int charIndex) { }

	public virtual int GetMaxByteCount(int charCount) { }

	public virtual int GetMaxCharCount(int byteCount) { }

}

