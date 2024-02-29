using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet.Connection;
using FishNet.Managing.Scened;
using FishNet.Object;
using UnityEngine;

public class BootstrapNetworkManager : NetworkBehaviour
{
    private static BootstrapNetworkManager instance;

    private void Awake()
    {
        instance = this;
    }

    public static void ChangeNetworkScene(string sceneName, string[] scenesToClose)
    {
        instance.CloseScenes(scenesToClose);

        SceneLookupData lookup = new SceneLookupData(sceneName);
        SceneLoadData sld = new SceneLoadData(sceneName);
        sld.PreferredActiveScene = new PreferredScene(lookup);

        NetworkConnection[] conns = instance.ServerManager.Clients.Values.ToArray();

        instance.SceneManager.LoadConnectionScenes(conns, sld);
    }

    [ServerRpc(RequireOwnership = false)]
    private void CloseScenes(string[] scenesToClose)
    {
        Debug.Log($"<color=red>{instance.ServerManager.Clients.Values.ToArray().Length}</color>");
        CloseScenesObserver(scenesToClose);
    }

    [ObserversRpc]
    private void CloseScenesObserver(string[] scenesToClose)
    {
        foreach (var sceneName in scenesToClose)
        {
            UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);
        }
    }
}
