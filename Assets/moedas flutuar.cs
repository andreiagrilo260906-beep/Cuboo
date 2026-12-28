using UnityEngine;

public class MoedaFlutuar : MonoBehaviour
{
    public float altura = 0.5f;      // quanto sobe e desce
    public float velocidade = 2f;    // rapidez do movimento
    public float rotacao = 90f;      // graus por segundo (0 = sem rodar)

    private Vector3 posicaoInicial;

    void Start()
    {
        posicaoInicial = transform.position;
    }

    void Update()
    {
        float novoY = posicaoInicial.y + Mathf.Sin(Time.time * velocidade) * altura;
        transform.position = new Vector3(posicaoInicial.x, novoY, posicaoInicial.z);

        transform.Rotate(0f, rotacao * Time.deltaTime, 0f);
    }
}