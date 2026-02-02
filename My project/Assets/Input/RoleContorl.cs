using Mono.Cecil.Cil;
using UnityEngine;


using UnityEngine.InputSystem;
using static UnityEngine.InputManagerEntry;
public class RoleContorl : MonoBehaviour
{
    public GameInputActions gameInputActions;
    [Tooltip("摄像机Transform引用")]
    public Transform cameraTransform;

    public Transform targetFollowTransform;//跟随目标

    private Vector3 offset;//摄像机于主角的相对位置

    public float rotationSpeed = 5.0f;//旋转速度
    public float jumpForce = 5;
    public Rigidbody playerRigidbody;



    public float speed = 100f;

    //更简洁的写法
    private Vector2 moveAxis => gameInputActions.Player.Move.ReadValue<Vector2>();

    private void Awake()
    {
        //实例化对象
        gameInputActions = new GameInputActions();

    }
    private void OnEnable()
    {
        gameInputActions.Player.Enable();//将rpgInputAction默认开启
    }
    private void OnDisable()
    {
        gameInputActions.Player.Disable();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody>();
        offset = cameraTransform.position - targetFollowTransform.position;

    }

    // Update is called once per frame
    void Update()
    {
        getMoveInput();
        getJumpInput();
        getCameraControlInput();
    }
    private void LateUpdate()
    {
       
    }
    private void getMoveInput()
    {
        
        if(moveAxis != Vector2.zero)//判断是否按下对应按键
        {
            playerMove(moveAxis.x, moveAxis.y);
        }
    }
    private void playerMove(float horizontal,float vertical)
    {
        // 沿摄像机前方移动
        Vector3 forward = cameraTransform.forward;
        forward.y = 0; // 保持在水平面移动
        forward.Normalize();

        //vertical 垂直方向 对应 w s
        transform.position += forward * vertical * speed * Time.deltaTime;
        // 如果需要左右移动，可以加入摄像机右方向
        Vector3 right = cameraTransform.right;
        right.y = 0;
        right.Normalize();

        //horizontal 水平方向 对应 a d
        transform.position += right * horizontal * speed * Time.deltaTime;
    

    //transform.Translate(new Vector3(horizontal, 0, vertical) * Time.deltaTime * speed, Space.Self);//相对自己坐标系的移动
}

    private void getJumpInput()
    {
        bool isJump = gameInputActions.Player.Jump.IsPressed();
        if(isJump)
        {

            playerRigidbody.AddForce(Vector3.up * jumpForce);
        }
    }
    private void getCameraControlInput()
    {
        // 先处理相机跟随目标移动
        if (targetFollowTransform != null && cameraTransform != null)
        {
            // 保持相机与目标的相对位置关系
            cameraTransform.position = targetFollowTransform.position + offset;
        }

        Vector2 cameraOffset = gameInputActions.Player.CameraControl.ReadValue<Vector2>();
        //判断是否有鼠标移动
        //判断获取cameraControl的输入设备是否触发偏移值
        if (cameraOffset != Vector2.zero)

        {
            Vector3 currentTargetPosition = targetFollowTransform.position;//获取当前目标位置
            //控制相机以targetFollowTransform对象为中心围绕世界坐标垂直轴进行水平旋转，旋转角度为cameraOffset水平方向返回的偏移值
            cameraTransform.RotateAround(currentTargetPosition, Vector3.up, cameraOffset.x);
            //控制相机以targetFollowTransform对象围绕相机自身水平轴进行垂直旋转，旋转角度为cameraOffset垂直方向返回的偏移值
            cameraTransform.RotateAround(currentTargetPosition, cameraTransform.right, -cameraOffset.y);
            // 旋转后更新相对位置偏移量
            offset = cameraTransform.position - currentTargetPosition;
        }

        cameraTransform.LookAt(targetFollowTransform);


    }

    //public void Jump(InputAction.CallbackContext ctx)//得到当前事件的阶段
    //{
    //    //if(ctx.phase==InputActionPhase.Started)//开始
    //    if(ctx.phase==InputActionPhase.Performed)//已执行
    //    {
    //        Debug.Log("Jump");
    //        rb.linearVelocity += Vector3.up * jumpForce;//线速度

    //        rb.linearVelocity+=Vector3.right*jumpForce;//斜着跳


    //    }
    //    //if(ctx.phase==InputActionPhase.Canceled)//取消

    //        //rb.angularVelocity += Vector3.up * jumpForce;
    //}
    //public void Move(InputAction.CallbackContext ctx)
    //{
    //    Debug.Log("Move");
    //    //role.transform.position+= transform.forward;
    //    if (ctx.phase == InputActionPhase.Started || ctx.phase == InputActionPhase.Performed)
    //    {
    //        Vector2 moveInput = ctx.ReadValue<Vector2>();
    //        Vector3 moveDirection = new Vector3(moveInput.x, 0, moveInput.y);
    //        transform.Translate(moveDirection * speed * Time.deltaTime);
    //    }


    //}

}
