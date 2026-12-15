namespace Tripolygon.UModelerX.Runtime;

public class BrushData
{
	internal enum BrushSizeType : int
	{
		Pixel = 0,
		Distance = 1,
		DistanceCentimeter = 2,
	}

	[Min(3)]
	public BrushSizeType sizeType; //Field offset: 0x10
	public float brushRadiusDistance; //Field offset: 0x14
	public int brushRadiusPixel; //Field offset: 0x18
	[Range(0, 1)]
	public float brushStrength; //Field offset: 0x1C
	public AnimationCurve fallOff; //Field offset: 0x20

	public float BrushRadiusDistance
	{
		 get { } //Length: 6
		 set { } //Length: 96
	}

	public int BrushRadiusPixel
	{
		 get { } //Length: 4
		 set { } //Length: 90
	}

	[ValidationRange(0, 1)]
	public float BrushStrength
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public AnimationCurve FallOff
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public BrushSizeType SizeType
	{
		 get { } //Length: 95
		 set { } //Length: 4
	}

	public BrushData() { }

	public static float DistanceOnPixel(Vector3 pos0, Vector3 pos1) { }

	public float get_BrushRadiusDistance() { }

	public int get_BrushRadiusPixel() { }

	public float get_BrushStrength() { }

	public AnimationCurve get_FallOff() { }

	public BrushSizeType get_SizeType() { }

	public float GetBrushPixelSize(Camera camera, Vector3 pickCenterPos) { }

	public float GetBrushSize(Matrix4x4 matrix, Vector3 pickCenterPos) { }

	public void set_BrushRadiusDistance(float value) { }

	public void set_BrushRadiusPixel(int value) { }

	public void set_BrushStrength(float value) { }

	public void set_FallOff(AnimationCurve value) { }

	public void set_SizeType(BrushSizeType value) { }

}

