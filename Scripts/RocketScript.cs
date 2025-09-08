using System.Collections;
using UnityEngine;

public class RocketScript : MonoBehaviour
{
    [SerializeField] float damage = 10f, delayDie;

    void Start()
    {
        StartCoroutine(DeadOtomation());
    }

    IEnumerator DeadOtomation()
    {
        yield return new WaitForSeconds(delayDie);
        Destroy(gameObject);
    }
}
