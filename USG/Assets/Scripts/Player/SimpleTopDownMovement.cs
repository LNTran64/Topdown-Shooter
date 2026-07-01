using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleTopDownMovement : MonoBehaviour
{
  [SerializeField]
  private float _speed = 20f;
  private Vector3 _moveInput = Vector2.zero;
  public void OnMove(InputValue value)
  {
    _moveInput = value.Get<Vector2>();
  }

  void Update()
  {
    transform.position += _moveInput * _speed * Time.deltaTime;
  }
}

//Script in entirety provided by CPSC 386 Tutorial Project 02