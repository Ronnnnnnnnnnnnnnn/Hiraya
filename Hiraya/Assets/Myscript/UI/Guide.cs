using TMPro;
using UnityEngine;

public class Guide : MonoBehaviour
{
    [Header("Gaano kalapit bago lumabas ang dashed box")]
    [SerializeField] float nearDistance = 3f;

    [Header("Mga object")]
    [SerializeField] GameObject bubble;
    [SerializeField] LanguageText label;
    [SerializeField] GameObject speakButton;
    [SerializeField] RectTransform ring;       // dashed box: kapag malapit na
    [SerializeField] RectTransform arrow;      // arrow: habang malayo pa
    [SerializeField] Transform player;
    [SerializeField] Camera view;
    [SerializeField] AudioSource voice;
    [SerializeField] Transform[] rooms;        // School, Home
    [SerializeField] Collider[] doors;         // pinto sa labas
    [SerializeField] Collider[] exits;         // labasan sa loob

    WordItem target;

    // pindot ng "?": lalabas ang gabay; pindot ulit: mawawala
    public void Press()
    {
        if (bubble.activeSelf)
        {
            Hide();
            return;
        }

        target = PickWord();
        if (target == null) label.ShowOther(0);
        else label.Show(target.Word.ToLower());

        speakButton.SetActive(target != null);
        bubble.SetActive(true);
        if (target == null) Invoke(nameof(Hide), 3f);
    }

    public void Speak()
    {
        voice.Stop();
        voice.PlayOneShot(target.Voice);
    }

    public void Hide()
    {
        CancelInvoke();
        target = null;
        bubble.SetActive(false);
        ring.gameObject.SetActive(false);
        arrow.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        if (target == null) return;
        if (GameData.IsFound(target.Word))   // nasagot na: tapos na ang gabay
        {
            Hide();
            return;
        }

        int goal = PlaceOf(target);
        int here = RoomAt(player.position);

        // susunod na pupuntahan: ang gamit, ang labasan ng maling kwarto, o ang pinto
        Collider next;
        if (here == goal) next = target.Area;
        else if (here >= 0) next = exits[here];
        else next = doors[goal];

        Vector3 edge = next.ClosestPoint(player.position);
        edge.y = player.position.y;
        bool near = Vector3.Distance(player.position, edge) < nearDistance;

        ring.gameObject.SetActive(near);       // dashed box kapag malapit na
        arrow.gameObject.SetActive(!near);     // arrow habang malayo pa

        if (near)
        {
            PutOnScreen(ring, view.WorldToScreenPoint(next.bounds.center));
            ring.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 4f) * 0.08f);   // kumikibot
        }
        else
        {
            PointArrow(next.bounds.center);
        }
    }
    // nasa tabi ng player ang arrow, nakaturo sa pupuntahan
    void PointArrow(Vector3 goTo)
    {
        Vector3 away = goTo - player.position;
        Vector2 direction = new Vector2(away.x, away.z * 0.88f).normalized;   // 0.88 dahil nakahilig ang camera
        Vector2 from = view.WorldToScreenPoint(player.position + Vector3.up);
        float distance = view.pixelHeight * (0.17f + Mathf.Sin(Time.time * 5f) * 0.012f);   // umuusad-usad

        PutOnScreen(arrow, from + direction * distance);
        arrow.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }

    // inilalagay ang UI sa pwestong iyon ng screen
    void PutOnScreen(RectTransform item, Vector2 screen)
    {
        Canvas canvas = item.GetComponentInParent<Canvas>();
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)item.parent, screen, uiCamera, out Vector3 spot);
        item.position = spot;
    }
    // pinakamalapit na salitang hindi pa nahahanap; uunahin ang nasa kwarto kung nasaan ang player
    WordItem PickWord()
    {
        int here = RoomAt(player.position);
        WordItem best = null;
        float bestScore = float.MaxValue;

        foreach (WordItem item in WordItem.All)
        {
            int place = PlaceOf(item);
            if (place < 0 || GameData.IsFound(item.Word)) continue;

            float score = place == here
                ? Vector3.Distance(player.position, item.transform.position)
                : 1000f + Vector3.Distance(player.position, doors[place].bounds.center);

            if (score < bestScore)
            {
                best = item;
                bestScore = score;
            }
        }
        return best;
    }

    int PlaceOf(WordItem item)
    {
        for (int i = 0; i < rooms.Length; i++)
            if (item.transform.IsChildOf(rooms[i])) return i;
        return -1;
    }

    int RoomAt(Vector3 position)
    {
        for (int i = 0; i < rooms.Length; i++)
            if (Vector3.Distance(position, rooms[i].position) < 20f) return i;
        return -1;   // nasa labas
    }
}
