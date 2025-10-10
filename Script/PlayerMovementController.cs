using UnityEngine;
using UnityEditor;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class PlayerMovementController : MonoBehaviour
{

    // Configuracion generals
    [Header("General Config")]
    [SerializeField] PlayerGeneralConfig PlayerConfig;
    [SerializeField] PlayerCrouchConfig CrouchConfiguration;
    [SerializeField] PlayerCameraConfiguration CameraConfiguration;
    [SerializeField] PlayerSoundConfiguration SoundEffects;

    [Space(10)]
    [Header("Jump Configuration")]
    [SerializeField] PlayerJumpConfig JumpConfiguration;
    [SerializeField] bool UseIsGrounded = true;
    [SerializeField] PlayerFloorDetectionConfig FloorDetectionConfig;

    [Header("Input controller")]
    [SerializeField] PlayerMovementInputController movementInputController;
    
    // Configuracion de salto
    float jumpElapsedTime = 0;
    
    // Configuracion de agachado
    float StandingColliderHeight;
    Vector3 StandingCollierCenter;

    // Estados del jugador
    bool isJumping = false;
    bool isSprinting = false;
    [HideInInspector] public bool isCrouching = false;

    // Manejo de inputs
    float inputHorizontal;
    float inputVertical;
    bool inputJump;
    bool inputCrouch;
    bool isGrounded;

    // Para manejar el movimeinto del jugador
    CharacterController cc;

    // Respawn 
    Vector3 respawnPosition;


    AudioSource audiosrc;

    void Start()
    {
        respawnPosition = transform.position;

        if (CameraConfiguration.PlayerCamera == null) CameraConfiguration.PlayerCamera = Camera.main;
        
        // Obtengo los componenetes de mi jugador
        cc = GetComponent<CharacterController>();

        // Configuro los parametros del collider 
        StandingColliderHeight = cc.height;
        StandingCollierCenter = cc.center;

    }

    // En el update actualizo los inputs del jugador
    void Update()
    {

        // Si el juego esta pausado cancelo la ejecucion
        if (Time.timeScale == 0) return;

        // Obtengo los inputs del jugador para el movimiento
        inputHorizontal = movementInputController.horizontalAxisValue;
        inputVertical = movementInputController.verticalAxisValue;

        // Control de agacharce
        inputCrouch = movementInputController.crouch;
        SetCrouched(inputCrouch);

        // Control de correr y caminar
        isSprinting = movementInputController.run;

        // Configuracion de grounded
        isGrounded = IsGrounded();

        // Si acciono la tecla de salto cambio el estado de jugador a saltando
        inputJump = movementInputController.jump;
        if (inputJump && !isJumping && isGrounded)
        {
            isJumping = true;
        }

        // Configuramos el audio source
        audiosrc = GetComponent<AudioSource>();

    }


    // Movieminto en fixed update
    private void FixedUpdate()
    {

        // Configuracion de salto
        HeadHittingDetect();

        float directionY = 0;
        if (isJumping)
        {

            // Agrego una fuerza de salto que se reduce segun el tiempo trascurrido
            directionY = Mathf.SmoothStep(JumpConfiguration.jumpForce, JumpConfiguration.jumpForce * 0.30f, jumpElapsedTime / JumpConfiguration.jumpTime) * Time.deltaTime;

            // Dejo de aumentar direccion en y cuando se alcaza el tiempo de salto
            jumpElapsedTime += Time.deltaTime;
            if (jumpElapsedTime >= JumpConfiguration.jumpTime)
            {
                isJumping = false;
                jumpElapsedTime = 0;
            }
        }
        directionY -= JumpConfiguration.gravity * Time.deltaTime;

        // Direccion de movimiento en cada eje
        float velocityAdittion = isSprinting && !isCrouching ? PlayerConfig.sprintAdittion : -(PlayerConfig.velocity * 0.50f);
        float directionX = inputHorizontal * (PlayerConfig.velocity + velocityAdittion) * Time.deltaTime;
        float directionZ = inputVertical * (PlayerConfig.velocity + velocityAdittion) * Time.deltaTime;

        // Obtengo la direccion objetivo segun la posicion de la camara
        Vector3 forward = CameraConfiguration.PlayerCamera.transform.forward;
        Vector3 right = CameraConfiguration.PlayerCamera.transform.right;

        // Elimino la componenete y de cada vector
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        // Cambio su amplitud basandome en los inputs del jugador
        forward *= directionZ;
        right *= directionX;

        // Si aprieta alguna tecla del los ejes x o z:
        if (CameraConfiguration.rotateWithCamera)
        {
            // Obtenemos la rotacion de la camara
            Vector3 cameraForward = CameraConfiguration.PlayerCamera.transform.forward;
            cameraForward.y = 0f; 
            cameraForward.Normalize();

            // Rotamos suavemente el personaje hacia la dirección de la cámara
            Quaternion targetRotation = Quaternion.LookRotation(cameraForward);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, CameraConfiguration.rotationSpeed * Time.deltaTime);
        }
        else if (directionX != 0 || directionZ != 0)
        {
            // Matetrucos para rotacion fluida
            float angle = Mathf.Atan2(forward.x + right.x, forward.z + right.z) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0, angle, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 0.15f);
        }


        // Detemrino direcciones de movimeinto y muevo el CharacterController
        Vector3 verticalDirection = Vector3.up * directionY;
        Vector3 horizontalDirection = forward + right;
        Vector3 movemet = verticalDirection + horizontalDirection;
        cc.Move(movemet);


    }
    // Funcion que hace que el jugador temrine su salto si se choca con el techo
    void HeadHittingDetect()
    {
        // Obtiene parametros para crear un reaycast un poco mas alto que el personaje
        float headHitDistance = 1.1f;
        Vector3 ccCenter = transform.TransformPoint(cc.center);
        float hitCalc = cc.height / 2f * headHitDistance;

        // Uncomment this line to see the Ray drawed in your characters head
        // Debug.DrawRay(ccCenter, Vector3.up * headHeight, Color.red);

        // Si el rayo choca con un objeto con collider
        if (Physics.Raycast(ccCenter, Vector3.up, hitCalc))
        {
            // Restaura el salto
            jumpElapsedTime = 0;
            isJumping = false;
        }
    }

    public bool IsGrounded()
    {

        if (UseIsGrounded) return cc.isGrounded;

        // Define la posición de origen del cubo (centro del personaje)
        Vector3 origin = transform.position + FloorDetectionConfig.checkBoxOffset;

        return  Physics.CheckBox(origin, FloorDetectionConfig.checkBox / 2);

    }

    // Retorno el valor de los inpus multiplicado por el valor del input correr]
    public Vector2 GetInputValues()
    {


        Vector3 inputValues = new Vector2(inputHorizontal, inputVertical);
        return inputValues;
    }
    public void SetCrouched(bool state)
    {
        if (isCrouching == state) return;

        // Cambio el estado del jugador 
        isCrouching = state;

        // Cambio la altura y el centro del controller
        cc.height = isCrouching ? CrouchConfiguration.CrouchColliderHeight : StandingColliderHeight;
        cc.center = isCrouching ? CrouchConfiguration.CrouchCollierCenter : StandingCollierCenter;
    }
    public bool IsRunning()
    {
        return isSprinting;
    }
    public void SetCameraRotation(bool state)
    {
        CameraConfiguration.rotateWithCamera = state;
    }

    public void ChangeCamera(Camera newCamera)
    {
        CameraConfiguration.PlayerCamera = newCamera;
    }

    public void Respawn()
    {
        transform.position = respawnPosition;
        if (SoundEffects.Respawn != null) audiosrc.PlayOneShot(SoundEffects.Respawn);

    }

    public void SaveCheackPoint()
    {
        respawnPosition = transform.position;
        if (SoundEffects.NewChekPoint != null) audiosrc.PlayOneShot(SoundEffects.NewChekPoint);

    }

    public void TeleportTo(Transform newPos)
    {
        transform.position = newPos.position;
        if (SoundEffects.Teleport != null) audiosrc.PlayOneShot(SoundEffects.Teleport);

    }

    private void OnDrawGizmosSelected()
    {

        if (UseIsGrounded) return;

        // Define la posición de origen del cubo (centro del personaje)
        Vector3 origin = transform.position + FloorDetectionConfig.checkBoxOffset;

        // Configura el color de los Gizmos
        if (isGrounded) Gizmos.color = Color.green;
        else Gizmos.color = Color.red;

        // Dibuja el cubo en la posición inicial (el origen del BoxCast)
        Gizmos.DrawWireCube(origin, FloorDetectionConfig.checkBox);
    }
}


[System.Serializable]
class PlayerGeneralConfig
{
    public float velocity = 5f;
    public float sprintAdittion = 3.5f;
}

[System.Serializable]
class PlayerJumpConfig
{
    public float jumpForce = 18f;
    public float jumpTime = 0.85f;
    public float gravity = 9.8f;
}

[System.Serializable]
class PlayerCrouchConfig
{

    public float CrouchColliderHeight;
    public Vector3 CrouchCollierCenter = new Vector3(0, 0.5f, 0);

}

[System.Serializable]
class PlayerCameraConfiguration
{
    public Camera PlayerCamera;
    public bool rotateWithCamera = false;
    public float rotationSpeed = 5;
}

[System.Serializable]
class PlayerFloorDetectionConfig
{
    public Vector3 checkBox = new Vector3(0.5f, 0.5f, 0.5f);
    public Vector3 checkBoxOffset = new Vector3(0, 0, 0);
    public float CastDistance = 1;
}


[System.Serializable]
class PlayerSoundConfiguration
{
    [Header("Sound Effects")]
    public AudioClip Jump;
    public AudioClip Crouch;
    public AudioClip StandUp;
   
    public AudioClip Respawn;
    public AudioClip NewChekPoint;
    
    public AudioClip Teleport;
}

#if UNITY_EDITOR
[CustomEditor(typeof(PlayerMovementController))]
public class PlayerMovementControllerEditor : Editor
{
    SerializedProperty PlayerConfigProp;
    SerializedProperty CrouchConfigurationProp;
    SerializedProperty CameraConfigurationProp;
    SerializedProperty SoundEffectsProp;


    SerializedProperty JumpConfigurationProp;
    SerializedProperty UseIsGroundedProp;
    SerializedProperty FloorDetectionConfigProp;

    SerializedProperty movementInputControllerProp;



    void OnEnable()
    {
        PlayerConfigProp = serializedObject.FindProperty("PlayerConfig");
        CrouchConfigurationProp = serializedObject.FindProperty("CrouchConfiguration");
        CameraConfigurationProp = serializedObject.FindProperty("CameraConfiguration");
        SoundEffectsProp = serializedObject.FindProperty("SoundEffects");

        JumpConfigurationProp = serializedObject.FindProperty("JumpConfiguration");
        UseIsGroundedProp = serializedObject.FindProperty("UseIsGrounded");
        FloorDetectionConfigProp = serializedObject.FindProperty("FloorDetectionConfig");
       
        
        movementInputControllerProp = serializedObject.FindProperty("movementInputController");



    }

    public override void OnInspectorGUI()
    {
        EditorGUILayout.PropertyField(PlayerConfigProp,true);
        EditorGUILayout.PropertyField(CrouchConfigurationProp,true);
        EditorGUILayout.PropertyField(CameraConfigurationProp,true);
        EditorGUILayout.PropertyField(SoundEffectsProp,true);

        // Mostrar la opción de disparar desde el Fire Point
        EditorGUILayout.PropertyField(JumpConfigurationProp, true);
        EditorGUILayout.PropertyField(UseIsGroundedProp);
        if (!UseIsGroundedProp.boolValue)
        {
            EditorGUILayout.PropertyField(FloorDetectionConfigProp,true);
        }

        EditorGUILayout.Space();
        EditorGUILayout.PropertyField(movementInputControllerProp);


        serializedObject.ApplyModifiedProperties();
    }
}
#endif

