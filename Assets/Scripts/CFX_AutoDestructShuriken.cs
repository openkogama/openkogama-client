using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

[RequireComponent(typeof(ParticleSystem))]
public class CFX_AutoDestructShuriken : MonoBehaviour
{
    public bool OnlyDeactivate;

    public CFX_AutoDestructShuriken() { }

    private void OnEnable()
    {
        StartCoroutine("CheckIfAlive");
    }

    private IEnumerator CheckIfAlive()
    {
        do
        {
            yield return new WaitForSeconds(0.5f);
        }
        while (GetComponent<ParticleSystem>().IsAlive(withChildren: true));
        if (OnlyDeactivate)
        {
            gameObject.SetActive(value: false);
        }
        else
        {
            Object.Destroy(gameObject);
        }
    }
}
