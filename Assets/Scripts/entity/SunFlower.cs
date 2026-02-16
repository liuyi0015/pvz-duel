
using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class SunFlower : Plant
{
    private static readonly int Glow = Animator.StringToHash("glow");
    public GameObject sunPrefab;
    private Animator _anim;
    public float minJumpDistance;
    public float maxJumpDistance;
    public float produceInterval;
    private float produceTimer=0;
    protected override void Start()
    {
        base.Start();
        _anim = GetComponent<Animator>();
    }
    void Update()
    {
        produceTimer += Time.deltaTime;
        if (produceTimer >= produceInterval)
        {
            produceTimer = 0;
            _anim.SetTrigger(Glow);
        }
    }
    public void ProduceSun()
    {
        GameObject go=Instantiate(sunPrefab, transform.position, Quaternion.identity);
        float distance = Random.Range(minJumpDistance, maxJumpDistance);
        distance=Random.Range(0, 2)<1?-distance:distance;
        Vector3 pos = transform.position;
        pos.x += distance;
        pos.x = Math.Clamp(pos.x, -7,7);//限制在屏幕内
        go.GetComponent<Sun>().JumpTo(pos,1f);
    }
}
