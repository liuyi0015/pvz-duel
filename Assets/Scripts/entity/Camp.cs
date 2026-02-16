using UnityEngine;

public enum Camp
{
    Player1,
    Player2,
}
public class CampComponent: MonoBehaviour
{
    public Camp camp;
}

public class CampUtil
{
    public static bool IsOwner(GameObject go, Camp camp)
    {
        CampComponent campC = go.GetComponent<CampComponent>();
        if (campC == null)
        {
            return false;
        }
        return campC.camp == camp;
    }
    public static bool IsEnemy(GameObject go, GameObject target)
    {
        CampComponent campC1 = go.GetComponent<CampComponent>();
        CampComponent campC2 = target.GetComponent<CampComponent>();
        if (campC1 == null|| campC2 == null)
        {
            return false;
        }
        return campC1.camp != campC2.camp;
    }
}