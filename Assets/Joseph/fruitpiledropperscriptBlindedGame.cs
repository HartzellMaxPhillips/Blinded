using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fruitpiledropperscriptBlindedGame : MonoBehaviour
{
    public int carrots;
    public int cucumbers; 
    public int tomatos;
    public float randomize; 
    public float offsettime;
    public List<GameObject> fruitList = new List<GameObject>();
    private WaitForSeconds wait;
    public IntData badFruitCount;
    void Start()
    {
        wait = new WaitForSeconds(offsettime);
    }
    public IEnumerator Dropfruit()
    {
        for (int i = 0; i < carrots; i++)
        {
            int x = Random.Range(0, 1);
            if (x == 0)
            {
                instanceAFruit(fruitList[0]);
            }
            else
            {
                instanceAFruit(fruitList[3]);
                badFruitCount.UpdateValue(1);
            }
            yield return wait;
        }
        for (int i = 0; i < cucumbers; i++)
        {
            int x = Random.Range(0, 1);
            if (x == 0)
            {
                instanceAFruit(fruitList[1]);
            }
            else
            {
                instanceAFruit(fruitList[4]);
                badFruitCount.UpdateValue(1);
            }
            yield return wait;
        }
        for (int i = 0; i < tomatos; i++)
        {
            int x = Random.Range(0, 1);
            if (x == 0)
            {
                instanceAFruit(fruitList[2]);
            }
            else
            {
                instanceAFruit(fruitList[5]);
                badFruitCount.UpdateValue(1);
            }
            if (badFruitCount.value <= 0)
            {
                for (int jackpot = 0; jackpot < 9; jackpot++)
                {
                    instanceAFruit(fruitList[5]);
                }
            }
            yield return wait;
        }
    }

    public void DropFruitNow()
    {
        StartCoroutine("Dropfruit");
    }
    private void instanceAFruit(GameObject fruit)
    {
        Vector3 position = new Vector3(Random.Range(-randomize, randomize), transform.position.y, Random.Range(-randomize, randomize));
        Instantiate(fruit, position, Quaternion.Euler(0, Random.Range(-randomize, randomize), 0));
    }
}
