using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class UIOption : MonoBehaviour
{
    [SerializeField] private Animator anim;
    public void Selected()
    {
        anim.SetTrigger("Selected");
    }
    public void Nomal()
    {
        anim.SetTrigger("Nomal");
    }
}