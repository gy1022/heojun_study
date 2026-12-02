// TODO 1: Unity 기본 기능을 사용하기 위한 네임스페이스
using UnityEngine;
// TODO 2: 새로운 Input System을 사용하기 위한 네임스페이스
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // TODO 3: 플레이어의 이동 속도를 기억하는 변수
    [SerializeField] private float moveSpeed = 3f;

    // TODO 4: 키보드의 가로·세로 입력을 기억하는 변수
    private Vector2 moveInput;

    public int playerHealth = 100;
    public int damage = 5;
    public int heal = 5;
    private void Update()
    {
        // TODO 5: 키보드 입력을 확인하는 함수 호출
        ReadInput();
        // TODO 6: 플레이어를 이동시키는 함수 호출
        Move();

        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            Damaged();
        }

        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            Healing();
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

    public void Damaged()
    {
        playerHealth -= damage;
    }
    public void Healing()
    {
        playerHealth += heal;
    }

}