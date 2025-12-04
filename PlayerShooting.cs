using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerShooting : MonoBehaviour
{
    public bool gamePlayableState = true;
    public GameObject bullet;
    public Transform firepoint;

    public AmmunitionManager ammoScript;

    private GameObject bulletCountAR_Curr;
    private GameObject bulletCountAR_Max;
    private GameObject bulletCountPistol_Curr;
    private GameObject bulletCountPistol_Max;
    private GameObject bulletCountShotgun_Curr;
    private GameObject bulletCountShotgun_Max;
    public GameObject reloadMsg0;
    public GameObject reloadMsg1;

    public int maxCapacity_AR = 20;
    public int currentAmmo_AR;
    public int maxCapacity_Pistol = 9; // REMEMBER TO SWITCH PUBLIC VAR'S TO PRIVATE
    public int currentAmmo_Pistol;
    public int maxCapacity_Shotgun = 7;
    public int currentAmmo_Shotgun;

    public bool hasAR = false;
    public bool hasPistol = false;
    public bool hasShotgun = false;

    public bool reloadingAR = false;
    public bool reoladingPistol = false;
    public bool reloadingShotgun = false;

    public float reloadTimeAR = 2f;
    public float reloadTimePistol = 1f;
    public float reloadTimeShotgun = 5f;

    void Start()
    {
        bulletCountAR_Curr = GameObject.Find("CurrentAmmoAR");
        bulletCountAR_Max = GameObject.Find("MaxAmmoAR");
        bulletCountPistol_Curr = GameObject.Find("CurrentAmmoPistol");
        bulletCountPistol_Max = GameObject.Find("MaxAmmoPistol");
        bulletCountShotgun_Curr = GameObject.Find("CurrentAmmoShotgun");
        bulletCountShotgun_Max = GameObject.Find("MaxAmmoShotgun");
    }

    void Update()
    {
        bulletCountAR_Curr.GetComponent<Text>().text = currentAmmo_AR.ToString();
        bulletCountAR_Max.GetComponent<Text>().text = ammoScript.arAmmo.ToString();
        bulletCountPistol_Curr.GetComponent<Text>().text = currentAmmo_Pistol.ToString();
        bulletCountPistol_Max.GetComponent<Text>().text = ammoScript.pistolAmmo.ToString();
        bulletCountShotgun_Curr.GetComponent<Text>().text = currentAmmo_Shotgun.ToString();
        bulletCountShotgun_Max.GetComponent<Text>().text = ammoScript.shotgunAmmo.ToString();

        if (hasAR == true)
        {
            AssaultRifle();
        }

        else if (hasPistol == true)
        {
            Pistol();
        }

        else
        {
            Shotgun();
        }
    }

    void AssaultRifle()
    {
        if (hasAR == true)
        {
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
            bulletCountAR_Curr.SetActive(false);
            bulletCountAR_Max.SetActive(false);
            reloadMsg0.SetActive(false);
            reloadMsg1.SetActive(false);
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

    void Pistol()
    {
        if (hasPistol == true)
        {
            bulletCountPistol_Curr.SetActive(true);
            bulletCountPistol_Max.SetActive(true);

            if (Input.GetButtonDown("Fire1") && currentAmmo_Pistol > 0)
            {
                ShootPistol();
            }

            if (currentAmmo_Pistol <= 0)
            {
                if (ammoScript.pistolAmmo > 0)
                {
                    reloadMsg0.SetActive(true);
                }

                else
                {
                    reloadMsg1.SetActive(true);
                }
            }

            if (Input.GetKeyDown(KeyCode.R) && ammoScript.pistolAmmo > 0)
            {
                if (reoladingPistol == false)
                {
                    StartCoroutine(ReloadPistol());
                }
            }
        }

        else
        {
            bulletCountPistol_Curr.SetActive(false);
            bulletCountPistol_Max.SetActive(false);
            reloadMsg0.SetActive(false);
            reloadMsg1.SetActive(false);
        }
    }

    void ShootPistol()
    {
        Instantiate(bullet, firepoint.position, firepoint.rotation);
        currentAmmo_Pistol --;
    }

    IEnumerator ReloadPistol()
    {
        reoladingPistol = true;
        int bulletsToLoadPistol = maxCapacity_Pistol - currentAmmo_Pistol;
        int bulletsToDeductPistol = (ammoScript.pistolAmmo >= bulletsToLoadPistol) ? bulletsToLoadPistol : ammoScript.pistolAmmo;
        yield return new WaitForSeconds(reloadTimePistol);
        ammoScript.pistolAmmo -= bulletsToDeductPistol;
        currentAmmo_Pistol += bulletsToDeductPistol;
        reloadMsg0.SetActive(false);
        reloadMsg1.SetActive(false);
        reoladingPistol = false;
    }

    void Shotgun()
    {
        if (hasShotgun == true)
        {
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
        int bulletsToDeduct = (ammoScript.shotgunAmmo >= bulletsToLoadShotgun) ? bulletsToLoadShotgun : ammoScript.shotgunAmmo;
        yield return new WaitForSeconds(reloadTimeShotgun);
        ammoScript.shotgunAmmo -= bulletsToDeduct;
        currentAmmo_Shotgun += bulletsToDeduct;
        reloadMsg0.SetActive(false);
        reloadMsg0.SetActive(false);
        reloadingShotgun = false;
    }
}
