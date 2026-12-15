using UnityEngine;
using UnityEngine.InputSystem;

public class Shooter : MonoBehaviour
{
    public GameObject projectile;  //발사체

    private Vector2 moveInput;

    [SerializeField] private float moveSpeed = 3f;
    public int health = 100;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ReadInput();
        Move();

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Instantiate(projectile, transform.position, Quaternion.identity);  //생성 시킨다.
        }

    }

    private void ReadInput()
    {
        // TODO 7: 이전 프레임의 입력값을 초기화
        moveInput = Vector2.zero;

        // TODO 8: 현재 연결된 키보드가 없으면 함수 종료
        if (Keyboard.current == null)
        {
            return;
        }

        // TODO 9: 왼쪽 방향키 또는 A 키 입력 처리
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
        {
            moveInput.x = -1f;
        }

        // TODO 10: 오른쪽 방향키 또는 D 키 입력 처리
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            moveInput.x = 1f;
        }

        // TODO 11: 아래쪽 방향키 또는 S 키 입력 처리
        if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed)
        {
            moveInput.y = -1f;
        }

        // TODO 12: 위쪽 방향키 또는 W 키 입력 처리
        if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
        {
            moveInput.y = 1f;
        }
    }

    private void Move()
    {
        // TODO 13: Vector2 입력값으로 Vector3 이동 방향 생성
        Vector3 direction = new Vector3(moveInput.x, moveInput.y, 0f);

        // TODO 14: 방향, 속도, 프레임 시간을 사용해 위치 변경
        transform.position += direction.normalized * moveSpeed * Time.deltaTime;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            health -= 10;      

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
