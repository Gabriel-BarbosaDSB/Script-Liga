using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    // Variáveis
    public static GameController gc;
    public Text lixoazulText;
    public Text lixoverdeText;
    public Text lixovermelhoText;
    public Text lixoamareloText;
    public Text lixomarromText;
    public Text lixopretoText;
    public Text lixocinzaText;
    public Text lixobrancoText;
    public int lixoazul;
    public int lixoverde;
    public int lixovermelho;
    public int lixoamarelo;
    public int lixomarrom;
    public int lixopreto;
    public int lixocinza;
    public int lixobranco;

    void Awake()
    {
        if (gc == null)
        {
            gc = this;
        } else if (gc != this)
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
