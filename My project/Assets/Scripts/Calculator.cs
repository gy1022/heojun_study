using System.Globalization;
using TMPro;
using UnityEngine;

public class Calculator : MonoBehaviour
{

    public TextMeshProUGUI textMaessage;

    public int Number1;
    public int Number2;

    public int Score = 0;

    public void ShowMessageText(string text)
    {
        textMaessage.text = text;
    }

    public void Calculate(int number)
    {
        Score += number;
        ShowMessageText(Score.ToString());
    }

    public void Pluse()
    {
        int returnNum = Number1 + Number2;
        ShowMessageText(returnNum.ToString());
    }

    public int Pluse2(int num1, int num2)
    {
        return num1 + num2;
    }

}
