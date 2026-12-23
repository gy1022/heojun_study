using UnityEngine;

public class ForCount : MonoBehaviour
{
    public int resultNumber = 0;

    void Start()
    {
        for(int i = 2; i <= 9; i++)
        {
            for (int j = 2; j <= 9; j++)
            {
                resultNumber = i * j;
                Debug.Log($"{resultNumber} : " + i.ToString() + "X" + j.ToString());
            }
        }
    }

}
