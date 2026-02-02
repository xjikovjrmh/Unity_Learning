using UnityEngine;
using UnityEngine.InputSystem;

public class CameraControllerManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public enum CameraMode
    {
        ThirdPerson,
        FirstPerson
    }

    [Header("摄像机模式设置")]
    public CameraMode currentMode = CameraMode.ThirdPerson;

    [Header("组件引用")]
    public GameObject thirdPersonCamera;

    public GameObject firstPersonCamera;

    public Transform targetFollow;//第三人称跟随目标

    [Header("第一人称设置")]
    public float mouseSensitivity = 2.0f;
    public float firstPersonMoveSpeed = 5.0f;

    //输入相关
    private PlayerInput playerInput;
    private CharacterController characterController;
    private Vector2 lookInput;
    private Vector2 moveInput;


    //第一人称旋转控制
    private float xRotation = 0f;
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        characterController = GetComponent<CharacterController>();

        // 初始化摄像机状态
        SwitchCameraMode(currentMode);
    }

    void Update()
    {

       

        HandleCameraMode();
    }

    /// <summary>
    /// 根据当前模式处理摄像机控制
    /// </summary>
    private void HandleCameraMode()
    {
        switch (currentMode)
        {
            case CameraMode.ThirdPerson:
                HandleThirdPerson();
                break;
            case CameraMode.FirstPerson:
                HandleFirstPerson();
                break;
        }
    }

    /// <summary>
    /// 处理第三人称控制
    /// </summary>
    private void HandleThirdPerson()
    {
        // 你的现有第三人称摄像机控制逻辑
        if (thirdPersonCamera != null && targetFollow != null)
        {
            // 相机跟随逻辑
            Vector3 desiredPosition = targetFollow.position - thirdPersonCamera.transform.forward * 5f;
            desiredPosition.y = targetFollow.position.y + 2f;
            thirdPersonCamera.transform.position = Vector3.Lerp(
                thirdPersonCamera.transform.position,
                desiredPosition,
                Time.deltaTime * 5f
            );
            thirdPersonCamera.transform.LookAt(targetFollow);
        }
    }

    /// <summary>
    /// 处理第一人称控制
    /// </summary>
    private void HandleFirstPerson()
    {
        // 获取输入
        GetFirstPersonInput();

        // 鼠标控制摄像机视角
        if (firstPersonCamera != null)
        {
            xRotation -= lookInput.y * mouseSensitivity;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            firstPersonCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            transform.Rotate(Vector3.up * lookInput.x * mouseSensitivity);
        }

        // WASD移动控制
        Vector3 moveDirection = transform.right * moveInput.x + transform.forward * moveInput.y;
        moveDirection *= firstPersonMoveSpeed * Time.deltaTime;

        // 应用重力
        Vector3 gravity = Physics.gravity * Time.deltaTime;
        moveDirection.y = gravity.y;

        if (characterController != null)
        {
            characterController.Move(moveDirection);
        }
    }

    /// <summary>
    /// 获取第一人称输入
    /// </summary>
    private void GetFirstPersonInput()
    {
        if (playerInput != null && playerInput.actions != null)
        {
            try
            {
                lookInput = playerInput.actions["Look"].ReadValue<Vector2>();
                moveInput = playerInput.actions["Move"].ReadValue<Vector2>();
            }
            catch
            {
                lookInput = Vector2.zero;
                moveInput = Vector2.zero;
            }
        }
    }

    /// <summary>
    /// 切换摄像机模式
    /// </summary>
    public void SwitchCameraMode(CameraMode mode)
    {
        currentMode = mode;

        // 启用/禁用相应的摄像机
        if (thirdPersonCamera != null)
            thirdPersonCamera.SetActive(currentMode == CameraMode.ThirdPerson);

        if (firstPersonCamera != null)
            firstPersonCamera.SetActive(currentMode == CameraMode.FirstPerson);

        // 根据模式启用/禁用相应的控制脚本
        ToggleControlScripts();
    }

    /// <summary>
    /// 切换控制脚本的启用状态
    /// </summary>
    private void ToggleControlScripts()
    {
        // 启用或禁用第三方控制脚本
        ThirdPersonMove thirdPersonMove = GetComponent<ThirdPersonMove>();
        if (thirdPersonMove != null)
        {
            thirdPersonMove.enabled = (currentMode == CameraMode.ThirdPerson);
        }

        // 如果有第一人称控制脚本，也可以在这里控制
        // FirstPersonController firstPersonController = GetComponent<FirstPersonController>();
        // if (firstPersonController != null)
        // {
        //     firstPersonController.enabled = (currentMode == CameraMode.FirstPerson);
        // }
    }

    /// <summary>
    /// 切换摄像机模式的输入回调
    /// </summary>
    /// OnSwitchCameraMode
    // 删除 Update 中的切换逻辑，恢复原来的输入回调方法
    public void OnSwitchCameraMode()
    {
        Debug.Log("切换摄像机模式");
        
       
            CameraMode newMode = currentMode == CameraMode.ThirdPerson ?
                CameraMode.FirstPerson : CameraMode.ThirdPerson;
            SwitchCameraMode(newMode);
        
    }
}
