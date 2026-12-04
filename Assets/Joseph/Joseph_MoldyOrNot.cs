using UnityEngine;

public class Joseph_MoldyOrNot : MonoBehaviour
{

    public GameAction Moldy_Object_Thrown_AwayAction, Non_Moldy_Object_Thrown_AwayAction  ;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Rotten"))
        {
            Moldy_Object_Thrown_AwayAction?.RaiseAction();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Good"))
        {
            Non_Moldy_Object_Thrown_AwayAction?.RaiseAction();
            Destroy(other.gameObject);
        }
    }
}
