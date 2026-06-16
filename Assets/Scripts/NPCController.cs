using UnityEngine;

public class NPCController : MonoBehaviour , Interactable
{

    [SerializeField] Dialouge dialogue;
    public void Interact()
    {
        StartCoroutine(DialogManager.Instance.ShowDialog(dialogue));
    }

   

}
