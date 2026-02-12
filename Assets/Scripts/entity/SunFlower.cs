
using UnityEngine;
using Random = UnityEngine.Random;

public class SunFlower : Plant
{
    private static readonly int Glow = Animator.StringToHash("glow");
    public GameObject sunPrefab;
    private Animator anim;
    public float minJumpDistance;
    public float maxJumpDistance;
    public float produceInterval;
    private float produceTimer=0;
    void Awake()
    {
        anim = GetComponent<Animator>();
    }
    void Start()
    {
        if (CampUtil.BelongPlayer2(gameObject))
        {
            //镜像对称
            GetComponent<SpriteRenderer>().flipX = true;
        }
    }
    void Update()
    {
        produceTimer += Time.deltaTime;
        if (produceTimer >= produceInterval)
        {
            produceTimer = 0;
            anim.SetTrigger(Glow);
        }
    }
    public void ProduceSun()
    {
        GameObject go=Instantiate(sunPrefab, transform.position, Quaternion.identity);
        float distance = Random.Range(minJumpDistance, maxJumpDistance);
        distance=Random.Range(0, 2)<1?-distance:distance;
        Vector3 pos = transform.position;
        pos.x += distance;
        go.GetComponent<Sun>().JumpTo(pos,1f);
    }
}
