using FMODUnity;
using System.Collections;
using UnityEngine;

public class HealAbility : BaseAbility
{
    public GameObject heal;
    public EventReference healSound;


    public override void Activate()
    {
        StartCoroutine(HealAbilityCoroutine());
        IDamagable player = gameObject.GetComponent<IDamagable>();
        RuntimeManager.PlayOneShot(healSound);
        player.TakeDamage(-50);
    }

    IEnumerator HealAbilityCoroutine()
    {
        GameObject Heal = Instantiate(objectToInstantiate, transform.position, Quaternion.identity);
        yield return new WaitForSeconds(1f);
        Destroy(Heal);
    }
}
