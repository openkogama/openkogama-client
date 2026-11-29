using System;
using UnityEngine;

public class NPCHealth : MonoBehaviour
{
    private float curHealth;
    public float MaxHealth;

    public bool isAlive { get => default; }
    public float Health { get => default; }

    public NPCHealth() { }

    private void Start() { }
    public void Interact(float amount) { }
}
