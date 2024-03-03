using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using FishNet.Connection;
using FishNet.Object;
using Steamworks;
using TMPro;
using UnityEngine;

public class CharacterSpawner : NetworkBehaviour
{
    public GameObject playerCharacter;
    public CinemachineFreeLook cam;

    public ThirdPersonController controller;
    public Action OnSelfSpawn;

    public override void OnStartClient()
    {
        base.OnStartClient();
        SpawnSelf(playerCharacter, Vector3.zero, LocalConnection, SteamFriends.GetPersonaName().ToString());
    }

    [ServerRpc(RequireOwnership = false)]
    private void SpawnSelf(GameObject obj, Vector3 spawnPoint, NetworkConnection conn, string playerName)
    {
        GameObject spawned = Instantiate(obj, spawnPoint, Quaternion.identity);
        SetUIName(spawned, playerName);
        ServerManager.Spawn(spawned, conn);
        RpcSavePlayerLocally(conn, spawned);
    }

    [TargetRpc]
    private void RpcSavePlayerLocally(NetworkConnection conn, GameObject obj)
    {
        controller = obj.GetComponent<ThirdPersonController>();
        SetUpCam(obj);
        OnSelfSpawn?.Invoke();
    }

    private void SetUpCam(GameObject player)
    {
        var target = player.transform.Find("LookAtTarget");

        cam.LookAt = target;
        cam.Follow = target;
    }

    private void SetUIName(GameObject spawned, string playerName)
    {
        spawned.transform.name = playerName;

        var textComponent = spawned.transform.Find("Canvas/Text_Name");

        if(textComponent.TryGetComponent<TMP_Text>(out TMP_Text Name))
        {
            Name.text = playerName;
        }

    }
}
