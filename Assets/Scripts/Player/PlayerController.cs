using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerController : MonoBehaviour
{
    //! Interface start
    /*
        (The interface is the part of the code that contains all of the information needed to use this script in other scripts.
        If you want to change something related to player movement go to the implementation part of this script.
        For more Information on why this is important see "A Philosophy of Software Design, John Ousterhout, p. 32")
    */

    public void freeze_player(bool value)
    {
        player_frozen = value;
        rb.linearVelocity = Vector3.zero;
    }

    //! Implementation start
    [SerializeField] private float player_acceleration = 10f;
    [SerializeField] private float player_max_speed = 10f;
    [SerializeField] private float player_sideways_speeed_multiplier = 0.5f;
    [SerializeField] private float player_jump_strength = 10f;
    private Inputs controls;
    private Transform feet_transform;
    private Vector3 feet_position;
    private Rigidbody rb;
    private static bool player_frozen;

    private void Awake()
    {
        fetch_components();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    // Ideal for Input checks
    void Update()
    {
    
    }

    // Fixed Update is called on a ficed rate for every game instance
    // Ideal for physics updates
    void FixedUpdate()
    {   
        //If the player is frozen, don't continue the movement
        if(player_frozen) return;

        //Sets movement_input to a Vector2
        Vector2 movement_input = controls.PlayerMovement.Movement.ReadValue<Vector2>();

        //Vectors that point foreward and to the right of the player
        Vector3 foreward = new Vector3((float ) Math.Sin(transform.rotation.eulerAngles.y * Math.PI / 180.0),0f,(float ) Math.Cos(transform.rotation.eulerAngles.y * Math.PI / 180.0));
        Vector3 right = new Vector3((float ) Math.Sin((transform.rotation.eulerAngles.y + 90) * Math.PI / 180.0),0f,(float ) Math.Cos((transform.rotation.eulerAngles.y+90) * Math.PI / 180.0));

        //Check for the max player speed or max sideways player speed 
        if ((rb.linearVelocity.magnitude < player_max_speed && movement_input.y > 0) || (rb.linearVelocity.magnitude < player_max_speed * player_sideways_speeed_multiplier && movement_input.y <= 0)) {
            //Use the foreward and right vectors to add force to these directions depending on input
            rb.AddForce((movement_input.y * foreward + movement_input.x * right) * player_acceleration); 
        }

        //Jumping
        controls.PlayerMovement.Jump.started += ctx => {
            feet_position = feet_transform.position;
            if (Physics.Raycast(feet_position,Vector3.down,0.2f,~(1 << 6)))
            rb.AddForce(Vector3.up * player_jump_strength);
        };
    }

    //This prevents memory leaks
    private void OnEnable() => controls.PlayerMovement.Enable();
    private void OnDisable() => controls.PlayerMovement.Disable();

    private void fetch_components()
    {
        controls = new Inputs();
        rb = GetComponent<Rigidbody>();
        feet_transform = transform.Find("Feet");

        /*
            Kleiner Guide für das neue Input System:

            Callback subcription für Events (Started/performed/canceled):
            controls.PlayerMovement.Jump.started += ctx => Debug.Log("Taste gedrückt");

            Zwischen Action Maps wechseln:
            controls.Player.Disable();
            controls.UI.Enable();

            Wenn man im Editor Interactions configuriert hat z.B. "Hold"
            controls.Player.ChargeAttack.performed += ctx =>
            {
            if (ctx.interaction is HoldInteraction)
            Debug.Log("Taste lange genug gehalten");
            };

            Aktives Gerät ermitteln
            controls.Player.Jump.performed += ctx =>
            {
                var device = ctx.control.device; // z. B. Gamepad oder Keyboard
                Debug.Log($"Ausgelöst von: {device.displayName}");
            };
        */
    }

}