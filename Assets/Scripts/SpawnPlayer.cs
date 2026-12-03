using UnityEngine;
using Unity.Netcode;

public class SpawnPlayer : NetworkBehaviour
{
    [SerializeField] private GameObject playerPrefab;

    public void SpawnPlayerCharacterForClient(ulong client, Vector3 position)
    {
        if (!IsServer) return;

        GameObject character = Instantiate (playerPrefab, position, Quaternion.identity);

        NetworkObject networkObject = character.GetComponent<NetworkObject> ();
        networkObject.SpawnWithOwnership(client);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
