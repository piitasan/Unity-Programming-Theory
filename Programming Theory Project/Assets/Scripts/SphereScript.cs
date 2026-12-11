
using UnityEngine;

public class SphereScript : ShapeScript
{
    public override void DisplayInfo() // POLYMORPHISM
    {
        GameManagerScript.Instance.UpdateShapeInfo(ShapeName, ShapeDesc, "A sphere has no edges or vertices!");
    }
}