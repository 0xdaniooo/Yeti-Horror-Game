using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AR_Script : MonoBehaviour
{
    public GameObject bullet;
    public GameObject FN_FAL;
    public Transform firepoint;
    public AmmunitionManager ammoScript;

    private GameObject bulletCountAR_Curr;
    private GameObject bulletCountAR_Max;
    public GameObject reloadMsg0;
    public GameObject reloadMsg1;

    public int maxCapacity_AR = 20;
    public int currentAmmo_AR;
    public bool hasAR = false;
    public bool reloadingAR = false;
    public float reloadTimeAR = 2f;

    public bool gameIsPlayable = true;

    void Start()
    {
        bulletCountAR_Curr = GameObject.Find("CurrentAmmoAR");
        bulletCountAR_Max = GameObject.Find("MaxAmmoAR");
    }

    void Update()
    {
        bulletCountAR_Curr.GetComponent<Text>().text = currentAmmo_AR.ToString();
        bulletCountAR_Max.GetComponent<Text>().text = ammoScript.arAmmo.ToString();

        AssaultRifle();
    }

    void AssaultRifle()
    {
        if (gameIsPlayable == true)
        {
            if (hasAR == true)
            {
                FN_FAL.SetActive(true);

                bulletCountAR_Curr.SetActive(true);
                bulletCountAR_Max.SetActive(true);

                if (Input.GetButtonDown("Fire1") && currentAmmo_AR > 0)
                {
                    ShootAR();
                }

                if (currentAmmo_AR <= 0)
                {
                    if (ammoScript.arAmmo > 0)
                    {
                        reloadMsg0.SetActive(true);
                    }

                    else
                    {
                        reloadMsg1.SetActive(true);
                    }
                }

                if (Input.GetKeyDown(KeyCode.R) && ammoScript.arAmmo > 0)
                {
                    if (reloadingAR == false)
                    {
                        StartCoroutine(ReloadAR());
                    }
                }
            }

            else
            {
                FN_FAL.SetActive(false);
                bulletCountAR_Curr.SetActive(false);
                bulletCountAR_Max.SetActive(false);
                reloadMsg0.SetActive(false);
                reloadMsg1.SetActive(false);
            }
        }
    }

    void ShootAR()
    {
        Instantiate(bullet, firepoint.position, firepoint.rotation);
        currentAmmo_AR --;
    }

    IEnumerator ReloadAR()
    {
        reloadingAR = true;
        int bulletsToLoadAR = maxCapacity_AR - currentAmmo_AR;
        int bulletsToDeductAR = (ammoScript.arAmmo >= bulletsToLoadAR) ? bulletsToLoadAR : ammoScript.arAmmo;
        yield return new WaitForSeconds(reloadTimeAR);
        ammoScript.arAmmo -= bulletsToDeductAR;
        currentAmmo_AR += bulletsToDeductAR;
        reloadMsg0.SetActive(false);
        reloadMsg1.SetActive(false);
        reloadingAR = false;
    }
}
