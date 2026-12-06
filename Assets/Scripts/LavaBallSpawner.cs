using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaBallSpawner : MonoBehaviour
{
    public GameObject objetoBola;
    public float tempoMin, tempoMax;
    public float xMin, xMax;

    private PlayerScript _playerScript;

    void Start()
    {
        _playerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerScript>();
        StartCoroutine(Create());
    }

    private IEnumerator Create()
    {
        // Criar bolas de lava, com base no tempo aleatório e na velocidade do jogador.
        if (_playerScript.velocidade > 0 && _playerScript.velocidade / 9 > 0)
        {
            yield return new WaitForSeconds(Random.Range(tempoMin, tempoMax) / (_playerScript.velocidade / 9));
        }
        else
        {
            yield return null;
        }

        if (PlayerScript.takingDamage == false && PlayerScript.closeToBarrier == false && PlayerScript.playing == true && _playerScript.vida > 0)
        {
            Instantiate(objetoBola, transform.position + (new Vector3(Random.Range(xMin, xMax), 0, 0)), transform.rotation);
        }

        StartCoroutine(Create());
    }
}
