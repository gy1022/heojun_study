using UnityEngine;
using TMPro;

public class UIData : MonoBehaviour
{
    public TextMeshProUGUI textMaessage;
    public TextMeshProUGUI itemCountText;
    public string showMessage;
    public int vendingMachineCoin;
    public int itemCola;
    public int itemWater;
    public int myMoney = 10000;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //textMaessage.text = showMessage;
        ShowMessageText(showMessage);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowMessageText(string text)
    {
        textMaessage.text = text;
    }

    public void ShowitemCountText(int Cola, int Water)
    {
        itemCountText.text = $"ÄÝ¶ó : {Cola}°³ \n ¹° : {Water}°³ \n µ· : {myMoney}¿ø";
    }

    public void InputCoin(int coin)
    {
        if (myMoney - coin < 0)
        {
            ShowMessageText($"°¡Áø µ·ÀÌ ºÎÁ·ÇÕ´Ï´Ù. ÅõÀÔ µ· {vendingMachineCoin}¿ø");
            return;
        }
        vendingMachineCoin += coin;
        myMoney -= coin;
        ShowMessageText($"{vendingMachineCoin}¿ø");
        ShowitemCountText(itemCola, itemWater);
    }

    public void BuyDrink(int coin)
    {
        if (vendingMachineCoin >= coin)
        {
            vendingMachineCoin -= coin;
            ShowMessageText($"{vendingMachineCoin}¿ø => È¹µæ");
        }
        else
        {
            ShowMessageText($"µ·ÀÌ ºÎÁ·ÇÕ´Ï´Ù. {vendingMachineCoin}¿ø");
        }
    }

    public void BuyCola(int coin)
    {
        if (vendingMachineCoin >= coin)
        {
            vendingMachineCoin -= coin;
            ShowMessageText($"{vendingMachineCoin}¿ø => È¹µæ");
            itemCola += 1;
            ShowitemCountText(itemCola, itemWater);
        }
        else
        {
            ShowMessageText($"µ·ÀÌ ºÎÁ·ÇÕ´Ï´Ù. {vendingMachineCoin}¿ø");
        }
    }

    public void BuyWater(int coin)
    {
        if (vendingMachineCoin >= coin)
        {
            vendingMachineCoin -= coin;
            ShowMessageText($"{vendingMachineCoin}¿ø => È¹µæ");
            itemWater += 1;
            ShowitemCountText(itemCola, itemWater);
        }
        else
        {
            ShowMessageText($"µ·ÀÌ ºÎÁ·ÇÕ´Ï´Ù. {vendingMachineCoin}¿ø");
        }
    }

    public void ReturnMoney()
    {
        myMoney += vendingMachineCoin;
        vendingMachineCoin = 0;
        ShowMessageText($"{vendingMachineCoin}¿ø => µ· ¹ÝÈ¯");
        ShowitemCountText(itemCola, itemWater);
    }

}
