using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WordProgress : MonoBehaviour
{
    [Header("Mga object")]
    [SerializeField] Transform player;
    [SerializeField] Transform[] rooms;   // School, Home
    [SerializeField] LanguageText label;
    [SerializeField] Image[] dots;
    [SerializeField] Color foundColor;
    [SerializeField] Color missingColor;

    void Update()
    {
        Transform room = CurrentRoom();
        int found = 0;
        int total = 0;

        foreach (WordItem item in WordItem.All)
        {
            if (room != null && !item.transform.IsChildOf(room)) continue;
            total++;
            if (GameData.IsFound(item.Word)) found++;
        }

        label.Show(found, total);

        for (int i = 0; i < dots.Length; i++)
        {
            dots[i].gameObject.SetActive(i < total);
            dots[i].color = i < found ? foundColor : missingColor;
        }
    }

    // null = nasa labas, kaya lahat ng salita ang bilang
    Transform CurrentRoom()
    {
        foreach (Transform room in rooms)
            if (Vector3.Distance(player.position, room.position) < 20f) return room;
        return null;
    }
}
