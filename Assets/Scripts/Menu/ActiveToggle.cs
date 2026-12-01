using UnityEngine;

public class ActiveToggle : MonoBehaviour
{
    //for some reason, Rowan accidentally deleted the first instance of this script
    //please kill him when you have the chance!!!!!
    public GameObject target;
    public void ToggleActive()
    {
        target.SetActive(!target.activeSelf);
    }
}
