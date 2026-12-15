namespace IK;

public class FloatCartesianBlend2D : CartesianBlend2D<Single>
{

	public FloatCartesianBlend2D() { }

	protected virtual float Multiply(float data, float multiplier) { }

	protected virtual float Sum(float x, float y) { }

}

