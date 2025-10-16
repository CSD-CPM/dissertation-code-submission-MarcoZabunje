using UnityEngine;
using MoreMountains.CorgiEngine;

public class DualSwitchDoor : MonoBehaviour
{
    public GameObject door;
    public bool switch1Active = false;
    public bool switch2Active = false;
    
    public void OnSwitch1Activated()
    {
        switch1Active = true;
        CheckBothSwitches();
    }
    
    public void OnSwitch2Activated()
    {
        switch2Active = true;
        CheckBothSwitches();
    }
    
    void CheckBothSwitches()
    {
        if (switch1Active && switch2Active)
        {
            if (door != null)
            {
                door.SetActive(false); // Opens door
                Debug.Log("Secret door opened!");
            }
        }
    }
}
