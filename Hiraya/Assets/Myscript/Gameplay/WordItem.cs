using System.Collections.Generic;
using UnityEngine;

public class WordItem : MonoBehaviour
{
    public static readonly List<WordItem> All = new List<WordItem>();

    [SerializeField] string word;
    [SerializeField] Sprite picture;
    [SerializeField] AudioClip voice;

    public string Word => word;
    public Sprite Picture => picture;
    public AudioClip Voice => voice;
    public Collider Area { get; private set; }

    void Awake() => Area = GetComponentInChildren<Collider>();
    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);
}