using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;

public class CombatManager : MonoBehaviour
{

    [SerializeField] List<Image> playerPositions, enemyPositions;

    public event Action OnStartCombat;
    public event Action OnEndCombat;

    private List<Combatant> combatantsList = new List<Combatant>();

    [SerializeField] private List<Combatant> playersOnField = new List<Combatant>();
    [SerializeField] private List<Combatant> enemysOnField = new List<Combatant>();

    public static CombatManager Instance { get; private set; }

    [SerializeField] private Canvas canvas;

    [SerializeField] private GameObject textBox, moveSelectionBox;
    [SerializeField] private TextMeshProUGUI moveSelectionTitleText, moveSelectionMove1Text, moveSelectionMove2Text, moveSelectionMove3Text, moveSelectionMove4Text;

    private void Awake()
    {
        Instance = this;
        
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
    }

   //private Coroutine enumerator = null;
    private int playerTurnCounter;
    private int enemyTurnCounter;
    private float playerTeamHealth;
    private float enemyTeamHealth;
    private bool isPlayersTurn;
    // Update is called once per frame
    public IEnumerator HandleUpdate()
    {
        Debug.Log("Starting Combat");

        isPlayersTurn = true;
        playerTurnCounter = 0;
        enemyTurnCounter = 0;

        //Do turn
        do 
        {
            

            playerTeamHealth = 0;
            enemyTeamHealth = 0;

            if (isPlayersTurn)
            {
                while(playersOnField[playerTurnCounter % playersOnField.Count].GetIsDeadStatus())//true if they are dead
                {
                    playerTurnCounter++;
                }

                yield return StartCoroutine(playersOnField[playerTurnCounter % playersOnField.Count].Attack(playersOnField, enemysOnField)); //start next person's turn

                playerTurnCounter++;

                isPlayersTurn = !isPlayersTurn;
            }
            else //enemy turn
            {
                while (enemysOnField[enemyTurnCounter % enemysOnField.Count].GetIsDeadStatus())//true if they are dead
                {
                    enemyTurnCounter++;
                }
                yield return StartCoroutine(enemysOnField[enemyTurnCounter % enemysOnField.Count].Attack(playersOnField, enemysOnField)); //start next person's turn

                enemyTurnCounter++;

                isPlayersTurn = !isPlayersTurn;

            }

            
            //get both teams's health
            for (int i = 0; i < combatantsList.Count; i++)
            {
                if (combatantsList[i].onFriendlyTeam)
                {
                    playerTeamHealth += combatantsList[i].GetHealth();
                }
                else
                {
                    enemyTeamHealth += combatantsList[i].GetHealth();
                }
            }

            
        } while (enemyTeamHealth > 0 && playerTeamHealth > 0);//stop when a team dies

        //check who died
        if (enemyTeamHealth <= 0)
        {
            playerWinsCombat();
        }

        if (playerTeamHealth <= 0)
        {
            playerLostCombat();
        }

    }

    private string flagToUpdateIfWin;
    public void StartCombat(List<Combatant> combatants, string flagToUpdate)//Use to update a flag after battle
    {
        flagToUpdateIfWin = flagToUpdate;//NEEDS TESTING
        StartCombat(combatants);
    }
    public void StartCombat(List<Combatant> combatants)
    {

        //yield return new WaitForEndOfFrame();

        //Reset variables
        
        enemysOnField.Clear();
        playersOnField.Clear();
        //enumerator = null;

        //Set up UI Elements
        canvas.gameObject.SetActive(true);
        

        //Set turn order
        combatantsList.Clear(); // Clear the list
            for(int i = 0; i < combatants.Count; i++) //Make a hard copy of the cobatants list
            {
                combatantsList.Add(combatants[i]);
            }

           for(int i = 0;i < combatantsList.Count; i++)
           {
            if (combatantsList[i].fixedTurnOrder) continue; //prevent swapping if the combatant's turn order is fixed
            
                Combatant temp = combatantsList[i];

            int randomIndex;
            do
            {
                randomIndex = UnityEngine.Random.Range(0, combatantsList.Count);

            } while (randomIndex == i);
                
            if (combatantsList[randomIndex].fixedTurnOrder) continue; //prevent swapping again

                combatantsList[i] = combatantsList[randomIndex];
                combatantsList[randomIndex] = temp;
           }

        //Place combatants
        int playersPlaced = 0;
        int enemysPlaced = 0;
            for(int i = 0; i < combatantsList.Count; i++)
        {
            if (combatantsList[i].onFriendlyTeam)
            {
                if(playersPlaced >= playerPositions.Count) Debug.LogError("More players entered then player slots available");
                combatantsList[i].SetInstance(playerPositions[playersPlaced].gameObject);
                playerPositions[playersPlaced].sprite = combatantsList[i].sprite;
                playerPositions[playersPlaced].gameObject.SetActive(true); //inActive by default
                combatantsList[i].ResetHealth(); //Reset their health
                playerPositions[playersPlaced].gameObject.GetComponentInChildren<Slider>().value = (combatantsList[i].GetHealth() / combatantsList[i].maxHealth); //set the health bars
                playersPlaced++;
                playersOnField.Add(combatantsList[i]);
               
            }
            else
            {
                if (enemysPlaced >= enemyPositions.Count) Debug.LogError("More enemys entered then enemy slots available");
                combatantsList[i].SetInstance(enemyPositions[enemysPlaced].gameObject);
                enemyPositions[enemysPlaced].sprite = combatantsList[i].sprite;
                enemyPositions[enemysPlaced].gameObject.SetActive(true);
                combatantsList[i].ResetHealth(); //Reset their health
                enemyPositions[enemysPlaced].gameObject.GetComponentInChildren<Slider>().value = (combatantsList[i].GetHealth() / combatantsList[i].maxHealth);
                enemysPlaced++;
                enemysOnField.Add(combatantsList[i]);
            }
        }

        //Make sure all enemys have full health
        ResetEnemyHealth();

        ClearAllEffects(); //clear all effects before the fight

        //Start Combat
        OnStartCombat?.Invoke(); //will begin to call HandleUpdate every Frame
        StartCoroutine(HandleUpdate());
    }

    private void playerWinsCombat()
    {
        //TODO: UPDATE FLAG

        //TODO: Say you won
        TypeMessage("You Win!");

        EndCombat();
    }

    private void playerLostCombat()
    {

        //TODO: Say you lost
        TypeMessage("You Lost :(");

        EndCombat();
    }

    private void EndCombat()
    {

        ClearAllEffects(); //clear all effects after the fight

        //Reset Canvas
        canvas.gameObject.SetActive(false);
        for (int i = 0; i < playerPositions.Count; i++)
        {
            //Reset canvas elements
            
            playerPositions[i].sprite = null;
            playerPositions[i].gameObject.SetActive(false);
            enemyPositions[i].sprite = null;
            enemyPositions[i].gameObject.SetActive(false);
        }


        //End Combat
        OnEndCombat?.Invoke();
    }

    private void ResetEnemyHealth()
    {
        for(int i = 0; i < enemysOnField.Count;i++)
        {
            enemysOnField[i].ResetHealth();
        }

        //also reset players health
        for (int i = 0; i < playersOnField.Count; i++)
        {
            playersOnField[i].ResetHealth();
        }
    }

    
    [SerializeField] float lettersPerSecond;
    [SerializeField] TextMeshProUGUI combatInformationText;
    public IEnumerator TypeMessage(string line)
    {
        textBox.SetActive(true);

        
        combatInformationText.text = "";
        foreach (var letter in line.ToCharArray())
        {
            if(Input.GetKeyDown(DataManager.keyCodes.ButtonA) || Input.GetKeyDown(DataManager.keyCodes.ButtonAAlt))//speed up dialoge
            {
                combatInformationText.text = line;
                break;
            }

            combatInformationText.text += letter;
            yield return new WaitForSeconds(1f / lettersPerSecond);
        }
        
        yield return new WaitForSeconds(.5f + (line.Length/20));

        textBox.SetActive(false);
    }

    

    public void SetMoveSelectionBoxText(bool turnOff, string titleMessage = "", int moveToHighlight = -1, List<string> moveList = null, string movesToSecoundaryHighlight = "0000")
    {
        Color highlightColor = DataManager.colors.textColors.HighlightMain;

        Color secoundHighlighColor = DataManager.colors.textColors.HighlightSecoundary;


        if (turnOff)
        {
            moveSelectionBox.SetActive(false);
            return;
        }

        moveSelectionBox.SetActive(true);

        moveSelectionTitleText.text = titleMessage;

        if (moveList.Count > 0 )
        {
            moveSelectionMove1Text.text = moveList[0];
        }
        else
        {
            moveSelectionMove1Text.text = "";
        }
        if (moveList.Count > 1)
        {
            moveSelectionMove2Text.text = moveList[1];
        }
        else
        {
            moveSelectionMove2Text.text = "";
        }
        if (moveList.Count > 2)
        {
            moveSelectionMove3Text.text = moveList[2];
        }
        else
        {
            moveSelectionMove3Text.text = "";
        }
        if (moveList.Count > 3)
        {
            moveSelectionMove4Text.text = moveList[3];
        }
        else
        {
            moveSelectionMove4Text.text = "";
        }

        //Secoundary Highlighting

        Color baseColor = DataManager.colors.textColors.Base;

        if (movesToSecoundaryHighlight[0] == '1')//the string is like a four bit counter each bit representing a slot
        {
            moveSelectionMove1Text.color = secoundHighlighColor;
        }
        else
        {
            moveSelectionMove1Text.color = baseColor;
        }

        if (movesToSecoundaryHighlight[1] == '1')
        {
            moveSelectionMove2Text.color = secoundHighlighColor;
        }
        else
        {
            moveSelectionMove2Text.color = baseColor;
        }

        if (movesToSecoundaryHighlight[2] == '1')
        {
            moveSelectionMove3Text.color = secoundHighlighColor;
        }
        else
        {
            moveSelectionMove3Text.color = baseColor;
        }

        if (movesToSecoundaryHighlight[3] == '1')
        {
            moveSelectionMove4Text.color = secoundHighlighColor;
        }
        else
        {
            moveSelectionMove4Text.color = baseColor;
        }

        //choice highlight

        if (moveToHighlight == 0)
        {
            moveSelectionMove1Text.color = highlightColor;
        }
       

        if (moveToHighlight == 1)
        {
            moveSelectionMove2Text.color = highlightColor;
        }
        

        if (moveToHighlight == 2)
        {
            moveSelectionMove3Text.color = highlightColor;
        }
        

        if (moveToHighlight == 3)
        {
            moveSelectionMove4Text.color = highlightColor;
        }
        

        

        
    }

    private void ClearAllEffects()
    {
        for (int i = 0; i < combatantsList.Count; i++)//clear all effects for all combatnats 
        {
            combatantsList[i].ClearAllEffects();
        }
    }
}
