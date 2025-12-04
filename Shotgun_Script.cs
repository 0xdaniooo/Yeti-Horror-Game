using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Shotgun_Script : MonoBehaviour
{
    public GameObject bullet;
    public GameObject M870;
    public Transform firepoint;
    public AmmunitionManager ammoScript;

    public GameObject bulletCountShotgun_Curr;
    public GameObject bulletCountShotgun_Max;
    public GameObject reloadMsg0;
    public GameObject reloadMsg1;
    //public Animator anim;

    public int maxCapacity_Shotgun = 7;
    public int currentAmmo_Shotgun;
    public bool hasShotgun = false;
    public bool reloadingShotgun = false;
    public float reloadTimeShotgun = 5f;

    public bool gameIsPlayable = true;

    void Start()
    {
        bulletCountShotgun_Curr = GameObject.Find("CurrentAmmoShotgun");
        bulletCountShotgun_Max = GameObject.Find("MaxAmmoShotgun");
        //anim = GetComponent<Animator>();
    }

    void Update()
    {
        bulletCountShotgun_Curr.GetComponent<Text>().text = currentAmmo_Shotgun.ToString();
        bulletCountShotgun_Max.GetComponent<Text>().text = ammoScript.shotgunAmmo.ToString();

        Shotgun();
    }

    void Shotgun()
    {
        if (gameIsPlayable == true)
        {
            if (hasShotgun == true)
            {
                //anim.SetBool("walkingWithWeapon", true);
                M870.SetActive(true);

                bulletCountShotgun_Curr.SetActive(true);
                bulletCountShotgun_Max.SetActive(true);

                if (Input.GetButtonDown("Fire1") && currentAmmo_Shotgun > 0)
                {
                    ShootShotgun();
                }

                if (currentAmmo_Shotgun <= 0)
                {
                    if (ammoScript.shotgunAmmo > 0)
                    {
                        reloadMsg0.SetActive(true);
                    }

                    else
                    {
                        reloadMsg1.SetActive(true);
                    }
                }

                if (Input.GetKeyDown(KeyCode.R) && ammoScript.shotgunAmmo > 0)
                {
                    if (reloadingShotgun == false)
                    {
                        StartCoroutine(ReloadShotgun());
                    }
                }
            }

            else
            {
                //anim.SetBool("walkingWithWeapon", false);
                M870.SetActive(false);
                bulletCountShotgun_Curr.SetActive(false);
                bulletCountShotgun_Max.SetActive(false);
                reloadMsg0.SetActive(false);
                reloadMsg1.SetActive(false);
            }
        }
    }

    void ShootShotgun()
    {
        Instantiate(bullet, firepoint.position, firepoint.rotation);
        currentAmmo_Shotgun --;
    }

    IEnumerator ReloadShotgun()
    {
        reloadingShotgun = true;
        int bulletsToLoadShotgun = maxCapacity_Shotgun - currentAmmo_Shotgun;
        int bulletsToDeductShotgun = (ammoScript.shotgunAmmo >= bulletsToLoadShotgun) ? bulletsToLoadShotgun : ammoScript.shotgunAmmo;
        yield return new WaitForSeconds(reloadTimeShotgun);
        ammoScript.shotgunAmmo -= bulletsToDeductShotgun;
        currentAmmo_Shotgun += bulletsToDeductShotgun;
        reloadMsg0.SetActive(false);
        reloadMsg1.SetActive(false);
        reloadingShotgun = false;
    }
}
