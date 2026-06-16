using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{

    [SerializeField] GameObject dialogBox;
    [SerializeField] TextMeshProUGUI dialogText;
    [SerializeField] Image dialogProfilePic;

    [SerializeField] int lettersPerSecond;

    public event Action OnShowDialog;
    public event Action OnHideDialog;

    public static DialogManager Instance { get; private set; }

    

    private void Awake()
    {
        Instance = this;
    }

    Dialouge dialog;

    int currentLine = 0;

    bool isTyping;

    public void HandleUpdate()
    {
        if((Input.GetKeyDown(DataManager.keyCodes.ButtonA) || Input.GetKeyDown(DataManager.keyCodes.ButtonAAlt)) && !isTyping)
        {
            ++currentLine;
            if(currentLine < dialog.Lines.Count)
            {
                StartCoroutine(TypeDialog(dialog.Lines[currentLine].message, dialog.Lines[currentLine].profilePic, dialog.Lines[currentLine].color));
            } 
            else
            {
                dialogBox.SetActive(false);
                OnHideDialog?.Invoke();
                
            }
        }
    }

    public IEnumerator ShowDialog(Dialouge dialog)
    {
        yield return new WaitForEndOfFrame();
        OnShowDialog?.Invoke();

        this.dialog = dialog;

        dialogBox.SetActive(true);

        StartCoroutine(TypeDialog(dialog.Lines[0].message, dialog.Lines[0].profilePic, dialog.Lines[0].color));

        currentLine = 0;
    }

    public IEnumerator TypeDialog(string line, Sprite profilePic, Color textColor)
    {
        yield return null; //1 fram buffer

        isTyping = true;
        dialogText.text = "";

        if(textColor == new Color(1, 1, 1, 0))//default color, so no specification
        {
            
            dialogText.color = DataManager.colors.textColors.Base;
        }
        else
        {
            
            dialogText.color = textColor;
        }

        dialogProfilePic.sprite = profilePic;

        

        foreach (var letter in line.ToCharArray())
        {
            if (Input.GetKeyDown(DataManager.keyCodes.ButtonA) || Input.GetKeyDown(DataManager.keyCodes.ButtonAAlt))//speed up dialoge
            {
                dialogText.text = line;
                break;
            }

            dialogText.text += letter;
            yield return new WaitForSeconds(1f / lettersPerSecond);

            
        }
        isTyping = false;
    }

    
}
