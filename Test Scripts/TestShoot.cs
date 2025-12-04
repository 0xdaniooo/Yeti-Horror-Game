using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestShoot : MonoBehaviour
{
    public GameObject bullet;
    private GameObject bulletCountCurr;
    private GameObject bulletCountMax;
    public GameObject reloadMsg0;
    public GameObject reloadMsg1;
    public AmmunitionManager ammoManager; // Total amount of bullets
    public Transform firepoint;
    public int bulletsPerMag = 20; // Bullets per magazine
    public int currentBullets = 20; // Current bullets in the magazine
    public float reloadTime = 2f;
    public bool hasGun = true;
    public bool reloading = false;
    public float messageTimer = 1f;
    
    void Start()
    {
        bulletCountCurr = GameObject.Find("CurrentAmmoAR");
        bulletCountMax = GameObject.Find("MaxAmmoAR");    
    }

    void Update()
    {
        Gun();

        bulletCountCurr.GetComponent<Text>().text = currentBullets.ToString();
        bulletCountMax.GetComponent<Text>().text = ammoManager.arAmmo.ToString();
    }

    void Shoot()
    {
        Instantiate(bullet, firepoint.position, firepoint.rotation);
        currentBullets --;
    }

    IEnumerator ReloadGun()
    {
        int bulletsToload = bulletsPerMag - currentBullets;
        int bulltesToDeduct = (ammoManager.arAmmo >= bulletsToload) ? bulletsToload : ammoManager.arAmmo;
        yield return new WaitForSeconds(reloadTime);
        ammoManager.arAmmo -= bulltesToDeduct;
        currentBullets += bulltesToDeduct;
        reloadMsg0.SetActive(false);
        reloadMsg1.SetActive(false);
        reloading = false;
    }

    void GunReloadMessage()
    {
        if (ammoManager.arAmmo > 0 && reloading == false)
        {
            print("Can reload");
            

            if (Input.GetKeyDown(KeyCode.R))
            {
                print("Gun reloading");
                reloading = true;
                StartCoroutine(ReloadGun());
            }
        }
    }

    void Gun()
    {
        if (hasGun == true)
        {
            bulletCountCurr.SetActive(true);
            bulletCountMax.SetActive(true);

            if (currentBullets > 0 )
            {
                if (Input.GetButtonDown("Fire1"))
                {
                    Shoot();
                }

                else 
                {
                    StartCoroutine(MessageDisplay());
                    if (Input.GetKeyDown(KeyCode.R))
                    {
                        print("Gun reload");
                        reloading = true;
                        StartCoroutine(ReloadGun());
                    }
                }
            }
        }

        else
        {
            bulletCountCurr.SetActive(false);
            bulletCountMax.SetActive(false);
        }
    }

    IEnumerator MessageDisplay()
    {
        reloadMsg0.SetActive(true);
        yield return new WaitForSeconds(messageTimer);
        reloadMsg0.SetActive(false);
    }
}    