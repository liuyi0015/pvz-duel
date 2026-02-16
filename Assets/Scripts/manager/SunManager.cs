
using TMPro;
using UnityEngine;

public class SunManager : MonoBehaviour
{
    public static SunManager Instance { get; private set; }
    public GameObject sunPrefab;
    public float generateSunInterval=10f;
    private float _generateSunTimer=0;
    public float fallTime = 3f;
    public int sun1=0;
    public TextMeshProUGUI sunPointText1;
    public GameObject sunTargetPoint1;
    [HideInInspector]
    public Vector3 textPos1;
    public int sun2=0;
    public TextMeshProUGUI sunPointText2;
    public GameObject sunTargetPoint2;
    [HideInInspector]
    public Vector3 textPos2;

    private void Awake()
    {
        Instance = this;
    }

    
    public void Start()
    {
        textPos1 = GetTextWorldPositionUnderCamera(sunTargetPoint1.gameObject);
        textPos2 = GetTextWorldPositionUnderCamera(sunTargetPoint2.gameObject);
        updateText();
    }
    private Vector3 GetTextWorldPositionUnderCamera(GameObject go)
    {
        Vector3 worldPos= Camera.main.ScreenToWorldPoint(go.transform.position);
        worldPos.z = 0;
        return worldPos;
    }

    private void Update()
    {
        _generateSunTimer += Time.deltaTime;
        if (_generateSunTimer > generateSunInterval)
        {
            ProduceSun();
            _generateSunTimer = 0;
        }
    }

    private void ProduceSun()
    {
        print("produce natural sun");
        float sunX = Random.Range(-7.0f, 6.0f);
        Vector2 beginPos = new Vector2(sunX, 6.0f);
        GameObject go = Instantiate(sunPrefab, beginPos, Quaternion.identity);
        float sunY = Random.Range(-4.0f, 4.0f);
        go.GetComponent<Sun>().Fall(new Vector2(sunX,sunY),fallTime);
    }

    private void updateText()
    {
        sunPointText1.text=sun1.ToString();
        sunPointText2.text=sun2.ToString();
    }

    public void AddSunPoint(int point, Camp camp)
    {
        if(camp==Camp.Player1)sun1+=point;
        else if (camp == Camp.Player2) sun2 += point;
        updateText();
    }
    public void SubSunPoint(int point,Camp camp)
    {
        if(camp==Camp.Player1)sun1-=point;
        else if (camp == Camp.Player2) sun2 -= point;
        updateText();
    }


    public int GetSun(Camp camp)
    {
        if (camp == Camp.Player1) return sun1;
        if (camp == Camp.Player2) return sun2;
        return -1;
    }
}
