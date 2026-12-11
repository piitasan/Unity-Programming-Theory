
using UnityEngine;

public class CylinderScript : ShapeScript
{
    public override void DisplayInfo() // POLYMORPHISM
    {
        GameManagerScript.Instance.UpdateShapeInfo(ShapeName, ShapeDesc, "A cylinder has two circular bases!");
    }
}