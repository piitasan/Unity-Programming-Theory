
using UnityEngine;

public class SphereScript : ShapeScript
{
    public override void DisplayInfo() // POLYMORPHISM
    {
        Debug.Log("Shape: " + ShapeName);
        Debug.Log("Description: " + ShapeDesc);
        Debug.Log("Unique Message: A sphere has no edges or vertices!");
    }
}