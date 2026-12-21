using TMPro;
using Unity.GraphToolkit.Editor;
using UnityEngine;

public class Player : MonoBehaviour
{
    private int _point;
    [SerializeField] private int _pointIncrease;
    [SerializeField] private int _pointDecrease;

    [SerializeField]private float _speed;
    private Vector3 _playerPos;
    public TextMeshProUGUI pointTMP;
    private void Start()
    {
        _point = 0;
        gameObject.transform.position = new Vector3(0, -3.5f, 0);  
    }
    private void Update()
    {
        _playerPos = transform.position;
        if (Input.GetKey(KeyCode.A))
        {
            _playerPos += _speed * Vector3.left * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.D))
        {
            _playerPos += _speed*Vector3.right * Time.deltaTime;
        }
        _playerPos.x = Mathf.Clamp(_playerPos.x, -3.8f, 3.8f);
        transform.position = _playerPos;

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("GreenCircle"))
        {
            _point += _pointIncrease;
            UpdatePointTMP();
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("RedCircle"))
        {
            _point += _pointDecrease;
            UpdatePointTMP();
            Destroy(collision.gameObject);
        }
    }
    private void UpdatePointTMP()
    {
        pointTMP.text = "Point: " + _point;
    }
}
