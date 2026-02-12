using UnityEngine;

public enum Camp
{
    Player1,
    Player2,
    Unattackable1,
    Unattackable2,
    Neutral
}

public class CampComponent:MonoBehaviour
{
    public Camp camp;
}
public class CampUtil
{
    public static bool IsEnemy(GameObject obj1, GameObject obj2)
    {
        Camp camp1 = obj1.GetComponent<CampComponent>().camp;
        Camp camp2 = obj2.GetComponent<CampComponent>().camp;
        if(camp1 == Camp.Player1 && camp2 == Camp.Player2 || camp1 == Camp.Player2 && camp2 == Camp.Player1)return true;
        if(camp1==Camp.Unattackable1&&camp2==Camp.Player2)return true;
        if(camp1==Camp.Unattackable2&&camp2==Camp.Player1)return true;
        return false;
    }

    public static bool BelongPlayer1(GameObject  obj)
    {
        Camp camp = obj.GetComponent<CampComponent>().camp;
        return camp == Camp.Player1||camp == Camp.Unattackable1;
    }
    public static bool BelongPlayer2(GameObject  obj)
    {
        Camp camp = obj.GetComponent<CampComponent>().camp;
        return camp == Camp.Player2||camp == Camp.Unattackable2;
    }
    
}