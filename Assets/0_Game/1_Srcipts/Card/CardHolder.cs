
using UnityEngine;

public class CardHolder : MonoBehaviour
{
    [Header("Card_Deck")]
    public Deck deck;
    private CharacterData playerData;

    public void Initialize(CharacterData data)
    {
        playerData = data;

        if (playerData == null)
        {
            Debug.LogError("CharacterData is null!");
            return;
        }

        if (playerData.startDeck == null)
        {
            Debug.LogError("Starting Deck is not assigned!");
            return;
        }

        deck.BuildDeck(playerData.startDeck.allCardData);
    }

    // Thêm card mới vào Draw Pile và All Cards
    public void AddCard(CardData card)
    {
        if (card == null || deck == null) return;

        deck.AddCardToDrawPile(card);
    }

    // Thêm CardInstance để giữ nguyên level
    public void AddCard(CardInstance card)
    {
        if (card == null || deck == null) return;

        deck.AddCardToDrawPile(card);
    }

    public void RemoveCard(CardData card)
    {
        if (card == null || deck == null) return;

        deck.RemoveFromDeck(card);
    }

}
