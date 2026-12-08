using System;
using NUnit.Framework;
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
    Transform Follow;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = posA.position;

        target = posB.position;
    }

    // Update is called once per frame
    void Update()
    {
        
       
            Looking();
            PingPong();
            Follower();  
            
        
    }

    private void PingPong()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        Vector3 goals = target - transform.position;
        if(goals.sqrMagnitude < .001f )
             target = (target == posB.position) ? posA.position : posB.position;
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
        Vector3 targetNormalize = (targetCharacter.position - transform.position).normalized;
        float look = Vector3.Dot(transform.forward, targetNormalize);
        if(look >= lookUmbral)
            Follow = targetCharacter;
    }
}
