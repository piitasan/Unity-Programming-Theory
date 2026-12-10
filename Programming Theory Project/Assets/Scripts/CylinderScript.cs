
using UnityEngine;

public class CylinderScript : ShapeScript
{
    public override void DisplayInfo() // POLYMORPHISM
    {
        Debug.Log("Shape: " + ShapeName);
        Debug.Log("Description: " + ShapeDesc);
        Debug.Log("Unique Message: A cylinder has two circular bases!");
    }
}