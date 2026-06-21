using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "enemyCombatant", menuName = "Combat/enemyCombatant")]
public class enemyCombatant : Combatant
{
    public override IEnumerator Attack(List<Combatant> players, List<Combatant> enemys)
    {

        yield return null;// 1 fram buffer

        

        yield return RandomAttack(players, enemys);

        yield return base.Attack(players, enemys);//handles effects after turn

    }

    public IEnumerator RandomAttack(List<Combatant> players, List<Combatant> enemys)
    {
        int randomMoveIndex = Random.Range(0, moveList.Count);
        Move randomMove = moveList[randomMoveIndex];

        List<Combatant> alivePlayers = new List<Combatant>();

        for(int i = 0; i < players.Count; i++)
        {
            if (!players[i].GetIsDeadStatus())
            {
                alivePlayers.Add(players[i]);
            }
        }

        List<Combatant> targets = new List<Combatant>();

        if(randomMove.isForFriends) //random friend
        {
            if (randomMove.numberOfTargets >= enemys.Count) //check if number of targets is enough to hit all enemys
            {
                targets = enemys;
                
            }
            else
            {

                for (int i = 0; i < randomMove.numberOfTargets; i++)
                {
                    int randomEnemyIndex = Random.Range(0, alivePlayers.Count);

                    if (targets.Contains(enemys[randomEnemyIndex]))
                    {
                        i--; //repeat
                    }
                    else
                    {
                        targets.Add(alivePlayers[randomEnemyIndex]);
                    }

                }
            }

        }
        else //random enemy
        {

            if(randomMove.numberOfTargets >= alivePlayers.Count) //check if number of targets is enough to hit all players
            {
                targets = alivePlayers;
            }
            else
            {
                for (int i = 0; i < randomMove.numberOfTargets; i++)
                {
                    int randomPlayerIndex = Random.Range(0, alivePlayers.Count);

                    if (targets.Contains(alivePlayers[randomPlayerIndex]))
                    {
                        i--; //repeat
                    }
                    else
                    {
                        targets.Add(alivePlayers[randomPlayerIndex]);
                    }

                }
            }

            yield return PlayAttackAnimation();
            yield return moveList[randomMoveIndex].Attack(targets, this);

            yield return new WaitForSeconds(1);

        }
    }
}
