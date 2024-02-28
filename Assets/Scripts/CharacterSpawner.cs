using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using FishNet.Connection;
using FishNet.Object;
using UnityEngine;

public class CharacterSpawner : NetworkBehaviour
{
    public GameObject playerCharacter;
    public CinemachineFreeLook cam;

    public override void OnStartClient()
    {
        base.OnStartClient();

        //GetComponent<CharacterSpawner>().enabled = false;
        SpawnSelf(playerCharacter, Vector3.zero, LocalConnection);
    }

    [ServerRpc(RequireOwnership = false)]
    private void SpawnSelf(GameObject obj, Vector3 spawnPoint, NetworkConnection conn)
    {
        GameObject spawned = Instantiate(obj, spawnPoint, Quaternion.identity);
        ServerManager.Spawn(spawned, conn);
        SetUpCam(spawned);
    }

    private void SetUpCam(GameObject player)
    {
        var target = player.transform.Find("LookAtTarget");

        cam.LookAt = target;
        cam.Follow = target;
    }
}
