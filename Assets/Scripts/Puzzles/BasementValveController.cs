using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;

public class BasementValveController : MonoBehaviour
{
    [Header("Valves")]
    public GameObject valve1;
    public GameObject valve2;
    public GameObject valve3;
    
    [Header("Glow Sprites")]
    public Sprite valveNormal;
    public Sprite valveGlowing;
    
    [Header("Portal")]
    public GameObject portal;
    
    [Header("Settings")]
    public float jovanHoldTime = 3f;
    public float miraHoldTime = 1.5f;
    
    private bool valve1Active = false;
    private bool valve2Active = false;
    private bool valve3Active = false;
    
    void Start()
    {
        if(portal) portal.SetActive(false);
        
        // Add Valve scripts to each
        if(valve1) valve1.AddComponent<ValveHolder>().Setup(this, 1, jovanHoldTime, miraHoldTime);
        if(valve2) valve2.AddComponent<ValveHolder>().Setup(this, 2, jovanHoldTime, miraHoldTime);
        if(valve3) valve3.AddComponent<ValveHolder>().Setup(this, 3, jovanHoldTime, miraHoldTime);
        
        Debug.Log("[BASEMENT] All three valves must be held simultaneously!");
        Debug.Log($"[BASEMENT] Jovan holds {jovanHoldTime}s, Mira holds {miraHoldTime}s");
    }
    
    void Update()
    {
        if(valve1Active && valve2Active && valve3Active)
        {
            Debug.Log("[BASEMENT] ALL VALVES ACTIVE - PORTAL OPENING!");
            if(portal) portal.SetActive(true);
            enabled = false; // Stop checking
        }
    }
    
    public void SetValveState(int valveNum, bool active)
    {
        switch(valveNum)
        {
            case 1: 
                valve1Active = active;
                SetGlow(valve1, active);
                break;
            case 2: 
                valve2Active = active;
                SetGlow(valve2, active);
                break;
            case 3: 
                valve3Active = active;
                SetGlow(valve3, active);
                break;
        }
    }
    
    void SetGlow(GameObject valve, bool glowing)
    {
        var sr = valve.GetComponent<SpriteRenderer>();
        if(sr)
        {
            sr.sprite = glowing ? valveGlowing : valveNormal;
        }
    }
}

public class ValveHolder : MonoBehaviour
{
    private BasementValveController controller;
    private int valveNum;
    private float jovanTime;
    private float miraTime;
    private Coroutine glowCoroutine;
    private ButtonActivated buttonActivated;
    
    public void Setup(BasementValveController ctrl, int num, float jTime, float mTime)
    {
        controller = ctrl;
        valveNum = num;
        jovanTime = jTime;
        miraTime = mTime;
        
        buttonActivated = GetComponent<ButtonActivated>();
        if(buttonActivated)
        {
            buttonActivated.OnActivation.AddListener(OnValveActivated);
        }
    }
    
    void OnValveActivated()
    {
        // Check which player activated
        Collider2D[] cols = Physics2D.OverlapBoxAll(transform.position, Vector2.one * 2f, 0f);
        
        float holdTime = miraTime; // Default
        foreach(var col in cols)
        {
            if(col.CompareTag("Player"))
            {
                if(col.gameObject.name.Contains("Jovan"))
                {
                    holdTime = jovanTime;
                    Debug.Log($"[VALVE {valveNum}] Jovan activated - {jovanTime}s hold");
                }
                else
                {
                    Debug.Log($"[VALVE {valveNum}] Mira activated - {miraTime}s hold");
                }
                break;
            }
        }
        
        if(glowCoroutine != null) StopCoroutine(glowCoroutine);
        glowCoroutine = StartCoroutine(HoldValve(holdTime));
    }
    
    IEnumerator HoldValve(float duration)
    {
        controller.SetValveState(valveNum, true);
        yield return new WaitForSeconds(duration);
        controller.SetValveState(valveNum, false);
    }
}