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
        itemCountText.text = $"콜라 : {Cola}개 \n 물 : {Water}개 \n 돈 : {myMoney}원";
    }

    public void InputCoin(int coin)
    {
        if (myMoney - coin < 0)
        {
            ShowMessageText($"가진 돈이 부족합니다. 투입 돈 {vendingMachineCoin}원");
            return;
        }
        vendingMachineCoin += coin;
        myMoney -= coin;
        ShowMessageText($"{vendingMachineCoin}원");
        ShowitemCountText(itemCola, itemWater);
    }

    public void BuyDrink(int coin)
    {
        if (vendingMachineCoin >= coin)
        {
            vendingMachineCoin -= coin;
            ShowMessageText($"{vendingMachineCoin}원 => 획득");
        }
        else
        {
            ShowMessageText($"돈이 부족합니다. {vendingMachineCoin}원");
        }
    }

    public void BuyCola(int coin)
    {
        if (vendingMachineCoin >= coin)
        {
            vendingMachineCoin -= coin;
            ShowMessageText($"{vendingMachineCoin}원 => 획득");
            itemCola += 1;
            ShowitemCountText(itemCola, itemWater);
        }
        else
        {
            ShowMessageText($"돈이 부족합니다. {vendingMachineCoin}원");
        }
    }

    public void BuyWater(int coin)
    {
        if (vendingMachineCoin >= coin)
        {
            vendingMachineCoin -= coin;
            ShowMessageText($"{vendingMachineCoin}원 => 획득");
            itemWater += 1;
            ShowitemCountText(itemCola, itemWater);
        }
        else
        {
            ShowMessageText($"돈이 부족합니다. {vendingMachineCoin}원");
        }
    }

    public void ReturnMoney()
    {
        myMoney += vendingMachineCoin;
        vendingMachineCoin = 0;
        ShowMessageText($"{vendingMachineCoin}원 => 돈 반환");
        ShowitemCountText(itemCola, itemWater);
    }
    public void SellCola(int coin)
    {
        if (itemCola > 0 )
        {
            myMoney += coin;
            ShowMessageText($"콜라 판매");
            itemCola -= 1;
            ShowitemCountText(itemCola, itemWater);
        }
        else
        {
            ShowMessageText($"콜라가 부족합니다.");
        }
    }
    public void SellWater(int coin)
    {
        if (itemWater > 0)
        {
            myMoney += coin;
            ShowMessageText($"물 판매");
            itemWater -= 1;
            ShowitemCountText(itemCola, itemWater);
        }
        else
        {
            ShowMessageText($"물이 부족합니다.");
        }
    }

}
