using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class ElevatorZone : MonoBehaviour
{
    public HallwaySequenceController controller;
    public GameObject elevator;
    public float descendSpeed = 3f;
    public float descendDistance = 10f;
    
    private int playersInside = 0;
    private bool moving = false;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if(!controller.codeEntered || moving) return; // Don't count until code entered
        
        if(other.CompareTag("Player"))
        {
            playersInside++;
            Debug.Log($"Players in elevator: {playersInside}/2");
            
            if(playersInside >= 2)
            {
                StartCoroutine(Descend());
            }
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if(!controller.codeEntered || moving) return;
        
        if(other.CompareTag("Player"))
        {
            playersInside--;
        }
    }
    
    IEnumerator Descend()
    {
        moving = true;
        Debug.Log("ELEVATOR DESCENDING!");
        
        Vector3 start = elevator.transform.position;
        Vector3 end = start + Vector3.down * descendDistance;
        float elapsed = 0f;
        
        while(elapsed < descendSpeed)
        {
            float t = elapsed / descendSpeed;
            float smoothT = t * t * (3f - 2f * t); // Smooth easing
            
            elevator.transform.position = Vector3.Lerp(start, end, smoothT);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        elevator.transform.position = end;
        
        yield return new WaitForSeconds(0.5f);
    }
}