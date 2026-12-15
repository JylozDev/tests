namespace Tripolygon.UModelerX.Runtime;

public interface ITexturePaintDataConvert
{

	public int ConvertHistroyAfter
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int ConvertHistroyCurrent
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public TexturePaintData ConvertPaintData
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int get_ConvertHistroyAfter() { }

	public int get_ConvertHistroyCurrent() { }

	public TexturePaintData get_ConvertPaintData() { }

	public void set_ConvertHistroyAfter(int value) { }

	public void set_ConvertHistroyCurrent(int value) { }

	public void set_ConvertPaintData(TexturePaintData value) { }

}

