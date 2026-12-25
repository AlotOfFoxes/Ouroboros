using TMPro;
using UnityEngine;


public class BoxUi : MonoBehaviour
{
    public TextMeshProUGUI header;
    public TextMeshProUGUI body;
    public TextMeshProUGUI second_body;
    public TextMeshProUGUI info;

    public void Open()
    {
        gameObject.SetActive(true);
    }
    public void Close()
    {
        gameObject.SetActive(false);
    
    }

    
}   
