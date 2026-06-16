using UnityEngine;
using UnityEngine.UI;

public class CameraManager : MonoBehaviour
{
    [SerializeField] Image leftSideBar, rightSideBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftSideBar.gameObject.SetActive(true);
        rightSideBar.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
