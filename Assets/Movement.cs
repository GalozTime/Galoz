using UnityEngine;

public class Movement : MonoBehaviour
{
    public Transform posA;
    public Transform posB;
    public Transform targetCharacter;

    public float speed = 3f;
    public float minDistnce = 1.5f;
    public float lookUmbral = .6f;
    private Vector3 target;

    private Vector3 endPosition;
    Transform Follow;
    bool canLook;
    bool activateLook;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    { 
        Follow = null;
        target = posB.position;
        canLook = true;
    }
    void Start()
    {
        transform.position = posA.position;
        endPosition = transform.position;

    }

    // Update is called once per frame
    void Update()
    {
       //Debug.Log($"Follow: {Follow != null} | canLook: {canLook} | activateLook: {activateLook}");
        
       if(Follow != null)
        {
            canLook = false;
            Follower(); 
            if(Vector3.Distance(transform.position, endPosition) > 25)
            {
                Follow = null;
                activateLook = true;
            }
        }
        else
        {
            PingPong();
            if(canLook)
                Looking(); 
        }
           
            
             
            
        
    }

    private void PingPong()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        Vector3 goals = target - transform.position;
        if(goals.sqrMagnitude < .001f)
        {
            target = (target == posB.position) ? posA.position : posB.position;
            endPosition = target;
            if (activateLook)
            {
                canLook = true;
                activateLook = false;
            }
                
        }
             
    }

    private void Follower()
    {
        if(targetCharacter == null) return;

        Vector3 direction = targetCharacter.position - transform.position;

        if(direction.sqrMagnitude > minDistnce * minDistnce)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetCharacter.position,
                speed * Time.deltaTime
            );
        }
    }

    private void Looking()
    {
        Debug.Log("Entrando en Looking");

        Vector3 targetNormalize = (targetCharacter.position - transform.position).normalized;
        float look = Vector3.Dot(transform.forward, targetNormalize);

        Debug.Log("Dot: " + look);

        if(look >= lookUmbral)
            Follow = targetCharacter;
    }
}
