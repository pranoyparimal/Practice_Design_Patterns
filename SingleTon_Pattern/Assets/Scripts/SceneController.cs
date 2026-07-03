using UnityEngine;
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{
    public Button StartBtn;

    private void Start()
    {
        if(SOManager.Instance != null)
        {
            StartBtn.onClick.AddListener(SOManager.Instance.StartGame);
        }
        else
        {
            Debug.Log($"The Generic Manager Instance is null.");
        }
    }
}
