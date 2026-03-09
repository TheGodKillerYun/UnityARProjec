using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class Regresar : MonoBehaviour
{
    public int Escena;

    public void Atras()
    {
        SceneManager.LoadScene(Escena);

    }
}
