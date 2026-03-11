using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class PlayerController : MonoBehaviourPunCallbacks
{
    [SerializeField] float rotateSpeed;
    PlayerInputs inputAction;
    CharacterController controller;
    Animator animator;
    Vector2 movementInput;
    Vector3 currentMovement;
    Quaternion rotateDir;
    bool isRun, isWalk;

    PhotonView pv;

    [SerializeField] CameraFollow myCameraScript;

    void onMovementAction(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        currentMovement.x = movementInput.x;
        currentMovement.z = movementInput.y;
        isWalk = movementInput.x != 0 || movementInput.y != 0;
    }

    private void Awake()
    {
        pv = GetComponentInParent<PhotonView>();

        if(!pv.IsMine)
        {
            Destroy(myCameraScript.gameObject);
        }

        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        inputAction = new PlayerInputs();

        inputAction.CharacterControlls.Movement.started += onMovementAction;
        inputAction.CharacterControlls.Movement.performed += onMovementAction;
        inputAction.CharacterControlls.Movement.canceled += onMovementAction;


        inputAction.CharacterControlls.Movement.started += OnCameraMovement;
        inputAction.CharacterControlls.Movement.performed += OnCameraMovement;
        inputAction.CharacterControlls.Movement.canceled += OnCameraMovement;

        inputAction.CharacterControlls.Run.started += onRun;
        inputAction.CharacterControlls.Run.canceled += onRun;
    }

    public override void OnEnable()
    {
        inputAction.CharacterControlls.Enable();
    }

    public override void OnDisable()
    {
        inputAction.CharacterControlls.Disable();
    }

    void PlayerRotate()
    {
        if(isWalk)
        {
            rotateDir = Quaternion.Lerp(
                transform.rotation,
                Quaternion.LookRotation(currentMovement),
                rotateSpeed * Time.deltaTime
                );
            transform.rotation = rotateDir;
        }
    }

    void onRun(InputAction.CallbackContext context)
    {
        isRun = context.ReadValueAsButton();
    }

    void AnimationControl()
    {
        animator.SetBool("isWalk", isWalk);
        animator.SetBool("isRun", isRun);
    }

    private void Update()
    {
        if (!pv.IsMine) return;
        AnimationControl();
        PlayerRotate();
    }

    private void FixedUpdate()
    {
        if (!pv.IsMine) return;
        controller.Move(currentMovement * Time.fixedDeltaTime);
    }

    void OnCameraMovement(InputAction.CallbackContext context)
    {
        myCameraScript.SetOffset(currentMovement);
    }

    public void Respawn()
    {
        controller.enabled = false;
        transform.position = Vector3.up;
        controller.enabled = true;
    }
}
