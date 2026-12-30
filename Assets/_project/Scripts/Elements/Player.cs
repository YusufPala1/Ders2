using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    private int _point;
    private Vector3 _playerPos;
    [SerializeField] private float _speed;
    [Header("Combo")]
    public float comboTimerInitVal = 2.5f;
    private float comboTimer;
    private int _afterComboCounter;
    public bool isComboActive = false;
    [Header("Scripts")]
    public GameDirector gameManager;

    private void OnEnable()
    {
        comboTimer = 0;
        _point = 0;
        _afterComboCounter = 0;
        gameObject.transform.position = new Vector3(0, -3.5f, 0);  
    }
    private void Update()
    {
        UpdatePlayerPosition();
        if (_afterComboCounter !=0) ComboTimer();
        if (_afterComboCounter >= 2) gameManager.uiManager.comboUI.UpdateCTSlider(comboTimer,_afterComboCounter);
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
        int multiplier = gameManager.buffManager.isBuffActive(buffType.DoublePoint) ? 2 : 1;
        if (DefaultAmount > 0)
        {
            _point += (DefaultAmount + over) * multiplier;
        }
        else _point += (DefaultAmount + over);
        PointUI.OnPointChanged?.Invoke(_point);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.TryGetComponent<Circle>(out Circle circle))
        {
            if (circle.CompareTag("GreenCircle"))
            {
                _afterComboCounter++;
                ResetComboTimer(comboTimerInitVal);
                if (_afterComboCounter >= 2) isComboActive = true;
                else isComboActive = false;
            }
            if(circle.CompareTag("RedCircle"))
            {
                
                _afterComboCounter = 0;
                comboTimer = .0f;
            }
            
            
            ComboUI.OnComboChanged?.Invoke(_afterComboCounter);

            if (_afterComboCounter < 2) isComboActive = false;
            CalculatePoint(circle.pointAmount);
            collision.gameObject.SetActive(false);
        }
        if (collision.gameObject.TryGetComponent<Buff>(out Buff buff)){
            if (buff.CompareTag("2xBuff"))
            {
                gameManager.buffManager.ActivateBuff(buff.buffType, buff.duration);
                buff.gameObject.SetActive(false);
            }
        }
    }
    private void ComboTimer()
    {
        comboTimer -= Time.deltaTime;
        if(comboTimer <= 0)
        { 
            comboTimer = 0;
            _afterComboCounter = 0;
            ComboUI.OnComboChanged?.Invoke( _afterComboCounter);
            isComboActive = false;

        }
    }
    private void ResetComboTimer(float timer)
    {
        comboTimer = timer;
    }
    
}
