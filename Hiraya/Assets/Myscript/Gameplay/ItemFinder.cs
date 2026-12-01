using UnityEngine;

public class ItemFinder : MonoBehaviour
{
    [SerializeField] GameObject lookButton;
    [SerializeField] WordCard card;
    [SerializeField] float reach = 1.5f;

    WordItem nearest;

    void Update()
    {
        nearest = FindNearest();
        lookButton.SetActive(nearest != null && !card.IsOpen);
    }

    public void Look()
    {
        if (nearest != null) card.Show(nearest);
    }

    WordItem FindNearest()
    {
        WordItem best = null;
        float bestDistance = reach;

        foreach (WordItem item in WordItem.All)
        {
            Vector3 edge = item.Area.ClosestPoint(transform.position);
            edge.y = transform.position.y;
            float distance = Vector3.Distance(transform.position, edge);

            if (distance < bestDistance)
            {
                best = item;
                bestDistance = distance;
            }
        }

        return best;
    }
}