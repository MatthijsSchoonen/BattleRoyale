using Photon.Pun;
using UnityEngine;
using static PickUp;
public class PickUp : MonoBehaviour
{
    public enum PickupType
    {
        Health,
        Ammo
    }

    public PickupType type;
    public int value;

    void OnTriggerEnter(Collider other)
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        if (other.CompareTag("Player"))
        {
            PlayerController player = GameManager.instance.GetPlayer(other.gameObject);

            if (type == PickupType.Health)
                player.photonView.RPC("Heal", player.photonPlayer, value);
            else if (type == PickupType.Ammo)
                player.photonView.RPC("GiveAmmo", player.photonPlayer, value);

            PhotonNetwork.Destroy(gameObject);
        }
    }
}
