using UnityEngine;

public class CardController : MonoBehaviour
{
    private bool isSelected = false;
    private Vector3 originalPosition;

    [SerializeField] float raiseAmount = 10f;

    void Start()
    {
        originalPosition = transform.position;
    }

    public void OnCardClicked()
    {
        if (!isSelected)
        {
            transform.position = originalPosition + Vector3.up * raiseAmount;
            isSelected = true;
        }
        else
        {
            transform.position = originalPosition;
            isSelected = false;
        }
    }

    public void MoveToRevealPlace(Vector3 revealPosition)
    {
        transform.position = revealPosition;
        isSelected = false;
    }
}