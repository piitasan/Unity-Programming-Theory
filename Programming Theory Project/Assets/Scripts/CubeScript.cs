
using UnityEngine;

public class CubeScript : ShapeScript
{
    public override void DisplayInfo() // POLYMORPHISM
    {
        GameManagerScript.Instance.UpdateShapeInfo(ShapeName, ShapeDesc, "A cube has six equal square faces!");
    }
}