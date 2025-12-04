using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Pistol_Script : MonoBehaviour
{
    public GameObject bullet;
    public GameObject HIPOWER9MM;
    public Transform firepoint;
    public AmmunitionManager ammoScript;

    private GameObject bulletCountPistol_Curr;
    private GameObject bulletCountPistol_Max;
    public GameObject reloadMsg0;
    public GameObject reloadMsg1;
    //private Animator anim;

    public int maxCapacity_Pistol = 9;
    public int currentAmmo_Pistol;
    public bool hasPistol = false;
    public bool reloadingPistol = false;
    public float reloadTimePistol = 1f;

    public bool gameIsPlayable = true;

    void Start()
    {
        bulletCountPistol_Curr = GameObject.Find("CurrentAmmoPistol");
        bulletCountPistol_Max = GameObject.Find("MaxAmmoPistol");
        //anim = GetComponent<Animator>();
    }

    void Update()
    {
        bulletCountPistol_Curr.GetComponent<Text>().text = currentAmmo_Pistol.ToString();
        bulletCountPistol_Max.GetComponent<Text>().text = ammoScript.pistolAmmo.ToString();

        Pistol();
    }

    void Pistol()
    {
        if (gameIsPlayable == true)
        {
            if (hasPistol == true)
            {
                //anim.SetBool("walkingWithWeapon", true);
                HIPOWER9MM.SetActive(true);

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
                    if (reloadingPistol == false)
                    {
                        StartCoroutine(ReloadPistol());
                    }
                }
            }

            else
            {
                //anim.SetBool("walkingWithWeapon", false);
                HIPOWER9MM.SetActive(false);
                bulletCountPistol_Curr.SetActive(false);
                bulletCountPistol_Max.SetActive(false);
                reloadMsg0.SetActive(false);
                reloadMsg1.SetActive(false);
            }
        }
    }

    void ShootPistol()
    {
        Instantiate(bullet, firepoint.position, firepoint.rotation);
        currentAmmo_Pistol --;
    }

    IEnumerator ReloadPistol()
    {
        reloadingPistol = true;
        int bulletsToLoadPistol = maxCapacity_Pistol - currentAmmo_Pistol;
        int bulletsToDeductPistol = (ammoScript.pistolAmmo >= bulletsToLoadPistol) ? bulletsToLoadPistol : ammoScript.pistolAmmo;
        yield return new WaitForSeconds(reloadTimePistol);
        ammoScript.pistolAmmo -= bulletsToDeductPistol;
        currentAmmo_Pistol += bulletsToDeductPistol;
        reloadMsg0.SetActive(false);
        reloadMsg1.SetActive(false);
        reloadingPistol = false;
    }
}
