
using UnityEngine;

public class CubeScript : ShapeScript
{
    public override void DisplayInfo() // POLYMORPHISM
    {
        Debug.Log("Shape: " + ShapeName);
        Debug.Log("Description: " + ShapeDesc);
        Debug.Log("Unique Message: A cube has six equal square faces!");
    }
}