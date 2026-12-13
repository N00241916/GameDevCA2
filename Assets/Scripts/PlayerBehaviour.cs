using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;

public class PlayerBehaviour : MonoBehaviour
{
    public float MoveSpeed = 10f;
    public float RotateSpeed = 75f;
    public float JumpVelocity = 5f;

    private float _vInput;
    private float _hInput;
    
    private Rigidbody _rb;
    public Transform orientation;

    Vector3 moveDirection;

    [SerializeField] AudioClip horseSound;
    [SerializeField] AudioClip eleSound;
    [SerializeField] float volume = 1f;

    //jumping variables
    
    private bool _isJumping;

    //jumping variablesfor Ground check
    public float DistanceToGround = 0.1f;
    public LayerMask GroundLayer;
    private CapsuleCollider _col;
    [SerializeField] Camera mainCamera;


    //shooting variables
   // this is where the Prefab we will  Instatiate (clone)
    public GameObject Bullet;
    public float BulletSpeed = 100f;
    private bool _isShooting;

    public float bulletAngle;
    [SerializeField] Transform bulletOrigin;

    private GameBehaviour _gameManager;
    public GameObject YouLose;

    public int maxAmmo = 10;
    public int currentAmmo = 10;
    public bool isReloading = false;
    [SerializeField] GameObject reloadUi; 
    [SerializeField] Slider reloadSlider; 
    private Coroutine reloadCoroutine;

//a method that checks if player is grounded



// Start is called once before the first execution of Update after the MonoBehaviour is created
void Start()
    {
    
        //acquire access to rb
        _rb = GetComponent<Rigidbody>();

        // get CapsuleCollider
        _col = GetComponent<CapsuleCollider>();

        //retrieve the _gameManager
        _gameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();

        
    }

    // onMove gets fired when the keys that are bound in the Input actions are
    // pressed or released. This send a Vector2 variable
    void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();
        _vInput = move.y * MoveSpeed;
        _hInput = move.x * MoveSpeed;
        //Debug.LogFormat("X:{0}, Y:{1} ", _vInput, _hInput);
    }


    //if player touches enemy HP gets deducted 1 in gameManager
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Enemy")
        {
            if (_gameManager.Health <= 1)
            {
                Time.timeScale = 0f;
                YouLose.SetActive(true);
                Cursor.lockState = CursorLockMode.Confined;
                Cursor.visible = true;
            }
            else
            {
                _gameManager.Health -= 1; // calls public Health var that triggers the GM setter
            }
        }
    }

    //isPlayer touching the Grounded LayerMask
    private bool IsGrounded()
    {
        //bottom of the player'capsule collider
        Vector3 capsuleBottom = new Vector3(_col.bounds.center.x, 
            _col.bounds.min.y, _col.bounds.center.z);

        return Physics.CheckCapsule(_col.bounds.center, capsuleBottom,
        DistanceToGround, GroundLayer,
        QueryTriggerInteraction.Ignore);
    }

    //FixedUpdate for Physics calculations
    void FixedUpdate()
    {
            // Move forward and backwards
        Vector3 forwardMovement = transform.forward * _vInput;

        // Move left and right
        Vector3 sideMovement = transform.right * _hInput;

        // Apply movement
        Vector3 movement = forwardMovement + sideMovement;

        _rb.MovePosition(_rb.position + movement * Time.fixedDeltaTime);

        
        //this moves and rotates the Player
    //    Vector3 rotation = Vector3.up * _hInput;
    //     Quaternion angleRot = Quaternion.Euler(rotation * Time.fixedDeltaTime);
    //     _rb.MovePosition(this.transform.position + this.transform.forward * _vInput * Time.fixedDeltaTime);
    //     _rb.MoveRotation(_rb.rotation * angleRot);

        //this makes the Player jump
        //with additonal GroundCheck 
        if (IsGrounded() && _isJumping)
            _rb.AddForce(Vector3.up * JumpVelocity, ForceMode.Impulse);
        _isJumping = false;


        //this is a shooting Check
        if (_isShooting)
        {
            if(currentAmmo > 0)
            {
                Vector3 shootOffset = new Vector3(0,0,1);
                Vector3 shootAngle = mainCamera.transform.rotation * shootOffset;
                GameObject newBullet = Instantiate(Bullet, bulletOrigin.transform.position + shootAngle, Quaternion.Euler(0, bulletAngle, 0));
                //get Bullet's RB
                Rigidbody BulletRB = newBullet.GetComponent<Rigidbody>();
                //drive Bullet forward via its RB
                BulletRB.linearVelocity = shootAngle * BulletSpeed;

                if (horseSound != null)
                {
                    float audioChance = Random.Range(1, 30);
                    Debug.Log(audioChance);
                    if(audioChance == 6 || audioChance == 7)
                    {
                        AudioSource.PlayClipAtPoint(eleSound, transform.position, volume);
                    }
                    else
                    {
                        AudioSource.PlayClipAtPoint(horseSound, transform.position, volume/2);
                    }
                    
                }

                currentAmmo -= 1;
            }
            else
            {
                StartReload();
            }
            
        }
        _isShooting = false;

    }



    //this updates the position using Transform object of Player Object
    void Update()
    {
        //updating private jump Flag -> note |= operator
        _isJumping |= Keyboard.current.spaceKey.wasPressedThisFrame;
        //updating isShooting Flag based on left Mouse Button
        _isShooting |= Mouse.current.leftButton.wasPressedThisFrame;
        
        
    }

    public void StartReload()
    {
        reloadCoroutine = StartCoroutine(Reload(30));
    }

    public void UpdateReloadBar(float currentValue, float maxValue)
    {
        reloadSlider.value = currentValue / maxValue;
    }

    public IEnumerator Reload(int reloadTime) //runs with StartCoroutine
    {
        if (isReloading)
            yield break;
        isReloading = true;
        reloadUi.SetActive(true);
        for (int i = 0; i <= reloadTime; i++)
        {
            yield return new WaitForSeconds(0.1f);
            UpdateReloadBar(i, reloadTime);
        }
        currentAmmo = maxAmmo;
        isReloading = false;
        reloadUi.SetActive(false);
    }

}
