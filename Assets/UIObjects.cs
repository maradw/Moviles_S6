using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;

public class UIObjects : NetworkBehaviour
{
   [SerializeField] Toggle isReady;
    [SerializeField] Button startButton;
    [SerializeField] GameObject lobbyImage;
    //[SerializeField] SceneMnanager sceneManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    PlayerState localPlayer;
    void Start()
    {
        //startButton.interactable = false;
        if (!IsServer)
        {
            // startButton.gameObject.SetActive(false);
        }
        if (localPlayer == null)
        {
            print("ta null" );
        }
        else if(localPlayer != null)
        {
            print("no e null");
        }
            lobbyImage.SetActive(true);
        /* if (NetworkManager.Singleton.LocalClient.PlayerObject != null)
         {
             localPlayer = NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerState>();
         }*/

        // Cada vez que cambia el toggle, se actualiza la variable en red
        isReady.onValueChanged.AddListener(OnReadyToggleChanged);
    }
    void OnReadyToggleChanged(bool value)
    {
        if (localPlayer != null)
        {
            localPlayer.SetPlayerState(value);
        }
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        // Aquí el PlayerObject local ya debería existir
        if (NetworkManager.Singleton.LocalClient.PlayerObject != null)
        {
            localPlayer = NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerState>();
        }

        lobbyImage.SetActive(false);
        startButton.interactable = false;

        startButton.gameObject.SetActive(IsServer);
    }
    public void SceneChange()
    {
        GameManager.Instance.SceneChanger("Game");
    }
    // Update is called once per frame
    void Update()
    {
        if (localPlayer == null)
        {
            print("ta null");
        }
        else if (localPlayer != null)
        {
            print("no e null");
        }

        /*    if (isReady.isOn)
            {
                Debug.Log("Ready");
            }
            else
            {
                Debug.Log("Not Ready");
            }*/
        if (!IsServer) return; // Solo el host evalúa
       
        bool allReady = false;

        if (NetworkManager.Singleton.ConnectedClientsList.Count > 0)
        {
            allReady = true; // asume true y desmiente dentro del bucle
            foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
            {
                var playerObj = client.PlayerObject;
                if (playerObj == null) { allReady = false; break; }

                var readyComp = playerObj.GetComponent<PlayerState>();
                if (readyComp == null || !readyComp.IsReady.Value)
                {
                    allReady = false;
                    break;
                }
            }
        }
        if (NetworkManager.Singleton.ConnectedClientsList.Count < 2)
            allReady = false;
        startButton.interactable = allReady;
    }

}

