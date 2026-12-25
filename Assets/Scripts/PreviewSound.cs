using System;
using UnityEngine;
using UnityEngine.Events;

public class PreviewSound : MonoBehaviour
{
    [SerializeField]
    private string soundCategory;
    [SerializeField]
    private bool playSelected;
    [SerializeField]
    private UnityEvent<string, int> onClick;
    private int index;

    public PreviewSound() { }

    private void Start()
    {
        if (playSelected)
        {
            index = -1;
            return;
        }
        string text = transform.parent.name.Substring(5);
        index = int.Parse(text.Substring(0, text.IndexOf(':')));
        if (index == 0)
        {
            Destroy(gameObject);
        }
    }

    public void OnClick()
    {
        if (onClick != null)
        {
            onClick.Invoke(soundCategory, index);
        }
    }
}
