using Unity.Netcode;
using UnityEngine;

public class PlayerState : NetworkBehaviour
{
    public NetworkVariable<bool> IsReady = new NetworkVariable<bool>(false,NetworkVariableReadPermission.Everyone,NetworkVariableWritePermission.Owner);
    void Start()
    {
        
    }
    public override void OnNetworkSpawn()
    {
        print("El jugador" + OwnerClientId + "Se a conectado");
    }
    public void SetPlayerState(bool state)
    {
        if (IsOwner)
        {
            IsReady.Value = state;
        }
    }
    void Update()
    {
        
    }
    public void SetData(PlayerData playerData)
    {
        /* accountID.Value = playerData.accountID;
         health.Value = playerData.health;
         attack.Value = playerData.attack;
         transform.position = playerData.position;*/
    }
}
public class PlayerData
{
    public string accountID;
    public Vector3 position;
    public int health;
    public int attack;
    public PlayerData(string ID, Vector3 pos, int heal, int attck)
    {
        accountID = ID;
        position = pos;
        health = heal;
        attack = attck;
        //
    }
}