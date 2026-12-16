using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class PlayerAbilityBase : MonoBehaviour
{
    protected Player player;

    protected Inputs inputs;

    private void OnValidate()
    {
        if(player == null)
        {
            player = GetComponent<Player>();
        }   
    }
    private void Awake()
    {
        inputs = new Inputs();
        inputs.Enable();


        Init();
        OnValidate();
        RegisteListeners();
    }

    private void OnDestroy()
    {
        RemoveListeners();
    }
    private void OnEnable()
    {
        if(inputs != null)
        inputs.Enable();
    }
    
    private void OnDisable()
    {
         inputs.Disable();
    }
    protected virtual void Init() { }
    protected virtual void RegisteListeners() { }
    protected virtual void RemoveListeners() { }
}
