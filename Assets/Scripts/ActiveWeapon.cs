using StarterAssets;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{
    [SerializeField] SO_Weapon startingWeaponSO;
    SO_Weapon currentWeaponSO;
    [SerializeField] CinemachineCamera playerFollowCamera;
    [SerializeField] Camera playerWeaponCamera;
    [SerializeField] GameObject zoomVignette;
    [SerializeField] TMP_Text ammoTxt;
    Animator animator;
    const string SHOOT_ANIM_NAME = "Shoot";
    StarterAssetsInputs starterAssetsInputs;
    Weapon currentWeapon;
    FirstPersonController firstPersonController;
    float timeSinceLastShot = 0f;
    float defaultRotationSpeed;
    float defaultFOV;
    int currentAmmo;

    public void SwitchWeapon(SO_Weapon weaponSO)
    {
        if (currentWeapon)
            Destroy(currentWeapon.gameObject);
        
        Weapon newWeapon = Instantiate(weaponSO.weaponPrefab, transform).GetComponent<Weapon>();
        currentWeapon = newWeapon;
        this.currentWeaponSO = weaponSO;
        UpdateAmmo(weaponSO.MagazineSize);
    }

    public void UpdateAmmo(int amount)
    {
        currentAmmo+=amount;
        if (currentAmmo > currentWeaponSO.MagazineSize)
            currentAmmo = currentWeaponSO.MagazineSize;
        ammoTxt.text = currentAmmo.ToString("D2");
    }

    void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
        animator = GetComponent<Animator>();
        firstPersonController = GetComponentInParent<FirstPersonController>();
        defaultFOV = playerFollowCamera.Lens.FieldOfView;
        defaultRotationSpeed = firstPersonController.RotationSpeed;
    }

    void Start()
    {
        SwitchWeapon(startingWeaponSO);
        UpdateAmmo(currentWeaponSO.MagazineSize);
    }

    void Update()
    {
        HandleShoot();
        HandleZoom();
    }

    void HandleShoot()
    {
        timeSinceLastShot += Time.deltaTime;
        if (!starterAssetsInputs.shoot) return;

        if (timeSinceLastShot >= currentWeaponSO.FireRate && currentAmmo > 0)
        {
           currentWeapon.Shoot(currentWeaponSO);
            animator.Play(SHOOT_ANIM_NAME, 0, 0f);
            timeSinceLastShot = 0f;
            UpdateAmmo(-1);
        }
        if (!currentWeaponSO.bIsAutomatic)
            starterAssetsInputs.ShootInput(false);        
    }

    void HandleZoom()
    {
        if (!currentWeaponSO.bCanZoom) return;

        if (starterAssetsInputs.zoom)
        {
            zoomVignette.SetActive(true);
            playerFollowCamera.Lens.FieldOfView = currentWeaponSO.ZoomAmount;
            playerWeaponCamera.fieldOfView = currentWeaponSO.ZoomAmount;
            firstPersonController.ChangeRotationSpeed(currentWeaponSO.ZoomRotationSpeed);
        }
        else 
            playerFollowCamera.Lens.FieldOfView = defaultFOV;
            playerWeaponCamera.fieldOfView = defaultFOV;
            firstPersonController.ChangeRotationSpeed(defaultRotationSpeed);
            zoomVignette.SetActive(false);
    }
}
