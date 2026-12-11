using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript Instance;

    [SerializeField] TextMeshProUGUI shapeNameTxt;
    [SerializeField] TextMeshProUGUI shapeDescTxt;
    [SerializeField] TextMeshProUGUI shapeUniqueMsgTxt;

    private void Awake()
    {
        Instance = this;    
    }

    public void UpdateShapeInfo(string sname, string desc, string umsg)
    {
        shapeNameTxt.text = sname;
        shapeDescTxt.text = desc;
        shapeUniqueMsgTxt.text = umsg;
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("TitleScreen");
    }
}