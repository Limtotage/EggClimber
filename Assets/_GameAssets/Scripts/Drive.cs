using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drive : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _frontTire;
    [SerializeField] private Rigidbody2D _backTire;
    [SerializeField] private Rigidbody2D _carBody;
    [SerializeField] private float _speed = 150f;
    [SerializeField] private float _turnSpeed = 300f;
    private float _moveInput;
    private void Update()
    {
        _moveInput = Input.GetAxis("Horizontal");
    }
    private void FixedUpdate()
    {
        _frontTire.AddTorque(-_moveInput * _speed * Time.fixedDeltaTime);
        _backTire.AddTorque(-_moveInput * _speed * Time.fixedDeltaTime);
        _carBody.AddTorque(_moveInput * _turnSpeed * Time.fixedDeltaTime);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Win"))
        {
            GameManager.Instance.LevelComplete();
        }
    }
}
