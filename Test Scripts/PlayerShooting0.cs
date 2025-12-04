using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerShooting0 : MonoBehaviour
{
    public GameObject bullet;
    public AmmunitionManager ammoScript;
    private GameObject bulletCountCurr;
    private GameObject bulletCountMax;
    public GameObject reloadMsg0;
    public GameObject reloadMsg1;
    public Transform firepoint;

    public int bulletsPerMag = 20;
    public int currentBullets;
    public float reloadTime = 2f;
    public bool hasGun = true;
    public bool reloading = false;

    void Start()
    {
        bulletCountCurr = GameObject.Find("CurrentAmmoAR");
        bulletCountMax = GameObject.Find("MaxAmmoAR");
    }
    void Update()
    {
        bulletCountCurr.GetComponent<Text>().text = currentBullets.ToString();
        bulletCountMax.GetComponent<Text>().text = ammoScript.arAmmo.ToString();
        Gun();
    }

    IEnumerator ReloadGun()
    {
        reloading = true;
        int bulletsToLoad = bulletsPerMag - currentBullets;
        int bulletsToDeduct = (ammoScript.arAmmo >= bulletsToLoad) ? bulletsToLoad : ammoScript.arAmmo;
        yield return new WaitForSeconds(reloadTime);
        ammoScript.arAmmo -= bulletsToDeduct;
        currentBullets += bulletsToDeduct;
        reloadMsg0.SetActive(false);
        reloadMsg1.SetActive(false);
        reloading = false;
    }
    
    void Gun()
    {
        if (hasGun == true)
        {
            bulletCountCurr.SetActive(true);
            bulletCountMax.SetActive(true);

            if (Input.GetButtonDown("Fire1") && currentBullets > 0)
            {
                Shoot();
            }

            if (currentBullets <= 0)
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
                if (reloading == false)
                {
                    StartCoroutine(ReloadGun());
                }
            }
        }

        else
        {
            bulletCountCurr.SetActive(false);
            bulletCountMax.SetActive(false);
            reloadMsg0.SetActive(false);
            reloadMsg1.SetActive(false);
        }
    }

    void Shoot()
    {
        Instantiate(bullet, firepoint.position, firepoint.rotation);
        currentBullets --;
    }
}
