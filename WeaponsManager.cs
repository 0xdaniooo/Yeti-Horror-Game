using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponsManager : MonoBehaviour
{
    public AR_Script FNFAL_Script;
    public Pistol_Script Hipower_Script;
    public Shotgun_Script M870_Script;
    public Animator anim;

    void Start()
    {
        FNFAL_Script = GameObject.FindGameObjectWithTag("Player").GetComponent<AR_Script>();
        Hipower_Script = GameObject.FindGameObjectWithTag("Player").GetComponent<Pistol_Script>();
        M870_Script = GameObject.FindGameObjectWithTag("Player").GetComponent<Shotgun_Script>();
        anim = GameObject.FindGameObjectWithTag("Player").GetComponent<Animator>();
    }
    public void AR_Action()
    {
        FNFAL_Script.hasAR = true;
        Hipower_Script.hasPistol = false;
        M870_Script.hasShotgun = false;
        anim.SetBool("walkingWithWeapon", true);
    }

    public void Shotgun_Action()
    {
        M870_Script.hasShotgun = true;
        Hipower_Script.hasPistol = false;
        FNFAL_Script.hasAR = false;
        anim.SetBool("walkingWithWeapon", true);
    }

    public void Pistol_Action()
    {
        Hipower_Script.hasPistol = true;
        M870_Script.hasShotgun = false;
        FNFAL_Script.hasAR = false;
        anim.SetBool("walkingWithWeapon", true);
    }

    public void PutAwayWeapons()
    {
        FNFAL_Script.hasAR = false;
        Hipower_Script.hasPistol = false;
        M870_Script.hasShotgun = false;
        anim.SetBool("walkingWithWeapon", false);
    }
}
