using UnityEditor.Tilemaps;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private bool _isMouving;
    [SerializeField]private float _speed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            gameObject.transform.rotation = Quaternion.Euler(0, 0, 90);
            gameObject.GetComponent<SpriteRenderer>().flipX = true;
            _isMouving = true;
        }else if (Input.GetKey(KeyCode.D))
        {
            gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);
            gameObject.GetComponent<SpriteRenderer>().flipX = true;
            _isMouving = true;
        } else if (Input.GetKey(KeyCode.S))
        {
            gameObject.transform.rotation = Quaternion.Euler(0, 0, 90);
            gameObject.GetComponent<SpriteRenderer>().flipX = false;
            _isMouving = true;
        }else if (Input.GetKey(KeyCode.A))
        {
            gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);
            gameObject.GetComponent<SpriteRenderer>().flipX = false;
            _isMouving = true;
        }
        else
        {
            _isMouving = false;
        }

        if (_isMouving)
        {
            if (gameObject.GetComponent<SpriteRenderer>().flipX)
            {
                gameObject.transform.Translate(Vector2.right * (Time.deltaTime*_speed));
            }
            else
            {
                gameObject.transform.Translate(Vector2.left * (Time.deltaTime * _speed));
            }
        }
    }
}
