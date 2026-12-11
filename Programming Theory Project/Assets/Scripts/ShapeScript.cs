using UnityEngine;

/* Source codes for Junior Programmer Pathway certificate */

/*
 * Implemented an Abstract Class
 * Prevents Shape from being used as a Standalone Concrete Shape
 */
public abstract class ShapeScript : MonoBehaviour
{
    // ENCAPSULATION - Private Attributes
    [SerializeField] private string shapeName;
    [SerializeField] private string shapeDesc;
    [SerializeField] private Color shapeColor;

    // ENCAPSULATION - Public Properties (Getter)
    public string ShapeName
    {
        get
        {
            return shapeName;
        }
    }

    public string ShapeDesc
    {
        get
        {
            return shapeDesc;
        }
    }
    
    protected virtual void Start()
    {
        ApplyColor();
    }

    private void ApplyColor()
    {
        MeshRenderer shapeRenderer = GetComponent<MeshRenderer>();
        shapeRenderer.material.color = shapeColor;
    }

    private void OnMouseDown()
    {
        Interact();
        DisplayInfo();
    }

    public abstract void DisplayInfo(); // ABSTRACTION

    public virtual void Interact() // INHERITANCE
    {
        Debug.Log("You clicked on " + shapeName + "!");
    }
}