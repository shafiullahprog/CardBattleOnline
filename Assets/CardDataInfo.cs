using TMPro;
using UnityEngine;

public class CardDataInfo : MonoBehaviour
{
    [SerializeField] CardData cardData;

    [SerializeField] TextMeshProUGUI cardName;
    [SerializeField] TextMeshProUGUI cardCost;
    [SerializeField] TextMeshProUGUI cardPower;

    private void Start()
    {
        SetData();
    }


    public void SetData()
    {
        cardName.text = cardData.name;
        cardCost.text = cardData.cost.ToString();
        cardPower.text = cardData.power.ToString();
    }
}
