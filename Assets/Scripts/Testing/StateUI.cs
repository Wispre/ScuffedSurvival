using System.Collections;
using System.Collections.Generic;
using FishNet.Connection;
using FishNet.Object;
using TMPro;
using UnityEngine;

public class StateUI : NetworkBehaviour
{
    public CharacterSpawner spawner;
    public TMP_Text textUI;

    private ThirdPersonController controller;

    void OnEnable()
    {
        spawner.OnSelfSpawn += Setup;
    }

    void OnDisable()
    {
        spawner.OnSelfSpawn -= Setup;

        if (controller != null)
        {
            controller.OnMovementStateChange -= ShowNewState;
        }
    }

    private void Setup()
    {
        controller = spawner.controller;
        controller.OnMovementStateChange += ShowNewState;
    }

    private void ShowNewState(MovementState state)
    {
        textUI.text = $"State: {state}";
    }

}
