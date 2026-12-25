using UnityEngine;

public class Player : MonoBehaviour
{
    private int _point;
    private Vector3 _playerPos;
    [SerializeField] private float _speed;
    [Header("Combo")]
    private int _afterComboCounter;
    [Header("Scripts")]
    public GameDirector gameManager;

    private void OnEnable()
    {
        _point = 0;
        _afterComboCounter = 0;
        gameObject.transform.position = new Vector3(0, -3.5f, 0);  
    }
    private void Update()
    {
        UpdatePlayerPosition();

    }
    
    private void UpdatePlayerPosition()
    {
        _playerPos = transform.position;
        if (Input.GetKey(KeyCode.A))
        {
            _playerPos += _speed * Vector3.left * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.D))
        {
            _playerPos += _speed * Vector3.right * Time.deltaTime;
        }
        _playerPos.x = Mathf.Clamp(_playerPos.x, gameManager.spawner.MinX, gameManager.spawner.MaxX);
        transform.position = _playerPos;
    }
    private void CalculatePoint(int DefaultAmount)
    {
        int over = _afterComboCounter / 6;
        _point += DefaultAmount + over;
        PointUI.OnPointChanged?.Invoke(_point);


    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.TryGetComponent<Circle>(out Circle circle))
        {
            if (circle.CompareTag("GreenCircle")) _afterComboCounter++;
            else _afterComboCounter = 0;
            ComboUI.OnComboChanged?.Invoke(_afterComboCounter);

            CalculatePoint(circle.pointAmount);
            collision.gameObject.SetActive(false);
        }
    }
    
}
