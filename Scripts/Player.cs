using UnityEngine;

public class Player : MonoBehaviour
{
    // Variáveis
    public float speed;
    public float jump;
    private Rigidbody2D rig;
    private Animator anime;

    // Double Jump
    [SerializeField] private bool isjump;
    [SerializeField]private bool doublejump;

    // GameController
    private GameController gcPlayer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gcPlayer = GameController.gc;
        gcPlayer.lixoazul = 0;
        gcPlayer.lixoverde = 0;
        gcPlayer.lixovermelho = 0;
        gcPlayer.lixoamarelo = 0;
        gcPlayer.lixomarrom = 0;
        gcPlayer.lixopreto = 0;
        gcPlayer.lixocinza = 0;
        gcPlayer.lixobranco = 0;
        gcPlayer.lixoazul.text = "0";
        gcPlayer.lixoverde.text = "0";
        gcPlayer.lixovermelho.text = "0";
        gcPlayer.lixoamarelo.text = "0";
        gcPlayer.lixomarrom.text = "0";
        gcPlayer.lixopreto.text = "0";
        gcPlayer.lixocinza.text = "0";
        gcPlayer.lixobranco.text = "0";
        rig = GetComponent<Rigidbody2D>();
        anime = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        Jump();
    }

    void Move()
    {
        Vector3 movement = new Vector3(Input.GetAxis("Horizontal"), 0f, 0f);
        transform.position += movement * Time.deltaTime * speed;

        if(Input.GetAxis("Horizontal") > 0)
        {
            anime.SetBool("walk", true);
            transform.eulerAngles = new Vector3 (0f, 0f, 0f);
        } else if (Input.GetAxis("Horizontal") <0){
            anime.SetBool("walk", true);
            transform.eulerAngles = new Vector3 (0f, 180f, 0f);
        } else{
            anime.SetBool("walk", false);
        }
    }

    void Jump()
    {
        if(Input.GetButtonDown("Jump"))
        {
            if (!isjump)
            {
                rig.AddForce(new Vector2(0f, jump), ForceMode2D.Impulse);
                isjump = true;
                doublejump = true;
                anime.SetBool("jump", true);
            } else if (doublejump){
                rig.AddForce(new Vector2(0f, jump), ForceMode2D.Impulse);
                doublejump = false;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isjump = false;
            anime.SetBool("jump", false);
        } 

        if (collision.gameObject.CompareTag("Lixo Azul"))
        {
            Destroy(collision.gameObject);
            gcPlayer.lixoazul++;
            gcPlayer.lixoazulText.text = gcPlayer.lixoazul.ToString();
        } else if (collision.gameObject.CompareTag("Lixo Amarelo"))
        {
            Destroy(collision.gameObject);
            gcPlayer.lixoamarelo++;
            gcPlayer.lixoamareloText.text = gcPlayer.lixoamarelo.ToString();
        } else if (collision.gameObject.CompareTag("Lixo Verde"))
        {
            Destroy(collision.gameObject);
            gcPlayer.lixoverde++;
            gcPlayer.lixoverdeText.text = gcPlayer.lixoverde.ToString();
        } else if (collision.gameObject.CompareTag("Lixo Vermelho"))
        {
            Destroy(collision.gameObject);
            gcPlayer.lixovermelho++;
            gcPlayer.lixovermelhoText.text = gcPlayer.lixovermelho.ToString();
        } else if (collision.gameObject.CompareTag("Lixo Marrom"))
        {
            Destroy(collision.gameObject);
            gcPlayer.lixomarrom++;
            gcPlayer.lixomarromText.text = gcPlayer.lixomarrom.ToString();
        } else if (collision.gameObject.CompareTag("Lixo Preto"))
        {
            Destroy(collision.gameObject);
            gcPlayer.lixopreto++;
            gcPlayer.lixopretoText.text = gcPlayer.lixopreto.ToString();
        } else if (collision.gameObject.CompareTag("Lixo Cinza"))
        {
            Destroy(collision.gameObject);
            gcPlayer.lixocinza++;
            gcPlayer.lixocinzaText.text = gcPlayer.lixocinza.ToString();
        } else if (collision.gameObject.CompareTag("Lixo Branco"))
        {
            Destroy(collision.gameObject);
            gcPlayer.lixobranco++;
            gcPlayer.lixobrancoText.text = gcPlayer.lixobranco.ToString();
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isjump = true;
        }
    }
}
