using NUnit.Framework.Interfaces;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "playerCombatant", menuName = "Combat/playerCombatant")]
public class playerCombatant : Combatant
{


    public override IEnumerator Attack(List<Combatant> players, List<Combatant> enemys)
    {
        yield return null; //1 frame buffer

        

        int moveIndex = 0;

        string moveSelectionTitleMessage = $"What will {combatantName} do?";

        List<string> moveListNames = new List<string>();

        for (int i = 0; i < moveList.Count; i++)
        {
            moveListNames.Add(moveList[i].displayName); //add all the move list names to a list
        }

        

    moveSelection:

        CombatManager.Instance.SetMoveSelectionBoxText(false, moveSelectionTitleMessage, moveIndex, moveListNames); //set up the info box

        do
        {
            if (Input.GetKeyDown(DataManager.keyCodes.ButtonRight) || Input.GetKeyDown(DataManager.keyCodes.ButtonRightAlt)) moveIndex++;
            if (Input.GetKeyDown(DataManager.keyCodes.ButtonLeft) || Input.GetKeyDown(DataManager.keyCodes.ButtonLeftAlt)) moveIndex--;
            if (Input.GetKeyDown(DataManager.keyCodes.ButtonUp) || Input.GetKeyDown(DataManager.keyCodes.ButtonUpAlt)) moveIndex -= (int)(moveList.Count / 2);
            if (Input.GetKeyDown(DataManager.keyCodes.ButtonDown) || Input.GetKeyDown(DataManager.keyCodes.ButtonDownAlt)) moveIndex += (int)(moveList.Count / 2);

            moveIndex = moveIndex % moveList.Count;

            if (moveIndex == -1) moveIndex = moveList.Count - 1;
            if (moveIndex == -2) moveIndex = moveList.Count -2; //Fix negative move index problem

            if (Input.GetKeyDown(DataManager.keyCodes.ButtonRight) || Input.GetKeyDown(DataManager.keyCodes.ButtonRightAlt) || Input.GetKeyDown(DataManager.keyCodes.ButtonLeft) || Input.GetKeyDown(DataManager.keyCodes.ButtonLeftAlt) || Input.GetKeyDown(DataManager.keyCodes.ButtonUp) || Input.GetKeyDown(DataManager.keyCodes.ButtonUpAlt) || Input.GetKeyDown(DataManager.keyCodes.ButtonDown) || Input.GetKeyDown(DataManager.keyCodes.ButtonDownAlt))
            {
                CombatManager.Instance.SetMoveSelectionBoxText(false, moveSelectionTitleMessage, moveIndex, moveListNames);
            }//only update the text if there is a change




            if (Input.GetKeyDown(DataManager.keyCodes.ButtonA) || Input.GetKeyDown(DataManager.keyCodes.ButtonAAlt)) break; //break on selection


            yield return null;

        } while (true);



        List<Combatant> potentialTargets = new List<Combatant>(); //used to swap between enemys and players

        List<Combatant> enemysToAttack = new List<Combatant>();

        if (moveList[moveIndex].isForFriends) //switch between friends or enemys
        {
            potentialTargets = players;
        }
        else
        {
            potentialTargets = enemys;
        }


        bool needToChooseTargets = true;

        //yield return null; //1 frame buffer

        List<Combatant> aliveEnemys = new List<Combatant>();

        for(int i = 0; i < potentialTargets.Count; i++)
        {
            if (!potentialTargets[i].GetIsDeadStatus()) //if enemy is not dead
            {
                aliveEnemys.Add(potentialTargets[i]); // add them to the list
            }
        }

        if (moveList[moveIndex].numberOfTargets >= aliveEnemys.Count) //Need to attack all enemys
        {
            for (int i = 0; i < aliveEnemys.Count; i++)
            {
                enemysToAttack.Add(aliveEnemys[i]); //add all alive enemys to the list
            }

            needToChooseTargets = false; //skip enemy selection
        }

        string highlightIndex = "0000"; //Four bits each repersenting an enemy 0 is off 1 is on


        //Displaying enemy selection

        int enemyToAttackIndex = 0;

        List<string> enemysNames = new List<string>();

        string enemySelectionTitleMessage = $"Select Target";

        if (needToChooseTargets)
        {
            

            for (int i = 0; i < potentialTargets.Count; i++) //Set up the array for enemy option list
            {
                enemysNames.Add(potentialTargets[i].combatantName);
            }

            

            CombatManager.Instance.SetMoveSelectionBoxText(false, enemySelectionTitleMessage, enemyToAttackIndex, enemysNames);
        }

    EnemySelection:

        yield return null; //1 frame buffer

        //if (needToChooseTargets)
        //{
        //    CombatManager.Instance.SetMoveSelectionBoxText(false, enemySelectionTitleMessage, enemyToAttackIndex, enemysNames, highlightIndex);
        //}

        
        

        while (needToChooseTargets)
        {
            if (Input.GetKeyDown(DataManager.keyCodes.ButtonRight) || Input.GetKeyDown(DataManager.keyCodes.ButtonRightAlt)) enemyToAttackIndex++;
            if (Input.GetKeyDown(DataManager.keyCodes.ButtonLeft) || Input.GetKeyDown(DataManager.keyCodes.ButtonLeftAlt)) enemyToAttackIndex--;
            if (Input.GetKeyDown(DataManager.keyCodes.ButtonUp) || Input.GetKeyDown(DataManager.keyCodes.ButtonUpAlt)) enemyToAttackIndex -= (int)(potentialTargets.Count /2); //moves it 2 if count is 4, else moves 1
            if (Input.GetKeyDown(DataManager.keyCodes.ButtonDown) || Input.GetKeyDown(DataManager.keyCodes.ButtonDownAlt)) enemyToAttackIndex += (int)(potentialTargets.Count / 2);

            enemyToAttackIndex = enemyToAttackIndex % potentialTargets.Count;

            if (enemyToAttackIndex == -1) enemyToAttackIndex = potentialTargets.Count - 1;
            if (enemyToAttackIndex == -2) enemyToAttackIndex = potentialTargets.Count - 2; //Fix negative move index problem

            if (Input.GetKeyDown(DataManager.keyCodes.ButtonRight) || Input.GetKeyDown(DataManager.keyCodes.ButtonRightAlt) || Input.GetKeyDown(DataManager.keyCodes.ButtonLeft) || Input.GetKeyDown(DataManager.keyCodes.ButtonLeftAlt) || Input.GetKeyDown(DataManager.keyCodes.ButtonUp) || Input.GetKeyDown(DataManager.keyCodes.ButtonUpAlt) || Input.GetKeyDown(DataManager.keyCodes.ButtonDown) || Input.GetKeyDown(DataManager.keyCodes.ButtonDownAlt))
            {
                CombatManager.Instance.SetMoveSelectionBoxText(false, enemySelectionTitleMessage, enemyToAttackIndex, enemysNames, highlightIndex);
            }//only update the text if there is a change




            if (Input.GetKeyDown(DataManager.keyCodes.ButtonA) || Input.GetKeyDown(DataManager.keyCodes.ButtonAAlt)) break; //break on selection

            if (Input.GetKeyDown(DataManager.keyCodes.ButtonB) || Input.GetKeyDown(DataManager.keyCodes.ButtonBAlt)) goto moveSelection; //if player pressed B for back go back to move selction


            yield return null;

        }

        //Mange selection
        if (needToChooseTargets)
        {

            if (highlightIndex[enemyToAttackIndex] == '0')//selected enemy is not already selected
            {
                enemysToAttack.Add(potentialTargets[enemyToAttackIndex]); //add the selected enemy to the target list

                char[] temp = highlightIndex.ToCharArray(); //set this enemy to highlighted
                temp[enemyToAttackIndex] = '1';
                highlightIndex = new string(temp);



                int numberOfTargetsCurrentlySelected = 0;
                for (int i = 0; i < highlightIndex.Length; i++)
                {
                    numberOfTargetsCurrentlySelected += (int)char.GetNumericValue(highlightIndex[i]);//count how many targets are selected
                }
                if (!(numberOfTargetsCurrentlySelected >= moveList[moveIndex].numberOfTargets))//Check if enough targets are selected
                {
                    //if not select another
                    goto EnemySelection;
                }

            }
            else //selected enemy is already selected, need to unselect
            {

                enemysToAttack.Remove(potentialTargets[enemyToAttackIndex]); //remove the selected enemy from the target list

                char[] temp = highlightIndex.ToCharArray(); //unset this enemy to highlighted
                temp[enemyToAttackIndex] = '0';
                highlightIndex = new string(temp);

                goto EnemySelection;
            }
        }


        CombatManager.Instance.SetMoveSelectionBoxText(true); // removes the move selection box


            yield return PlayAttackAnimation();
            yield return moveList[moveIndex].Attack(enemysToAttack, this);

        yield return base.Attack(players, enemys);//handles effects

        yield return new WaitForSeconds(1);



        


    }
}
