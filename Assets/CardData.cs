[System.Serializable]
public class CardData
{
    public int id;
    public string name;
    public int cost;
    public int power;
    public CardAbility ability;
}

[System.Serializable]
public class CardAbility
{
    public string type;
    public int value;
}

[System.Serializable]
public class CardDatabase
{
    public CardData[] cards;

    public CardData GetCard(int id)
    {
        foreach (CardData card in cards)
        {
            if (card.id == id)
                return card;
        }
        return null;
    }
}