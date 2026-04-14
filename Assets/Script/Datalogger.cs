using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class DataLogger : MonoBehaviour
{
    // Singleton : une seule instance accessible partout
    public static DataLogger Instance;

    private int nombreClics = 0;
    private float tempsDebut;
    private List<string> logs = new List<string>();
    private Transform playerTransform;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        tempsDebut = Time.time;
        playerTransform = GameObject.FindWithTag("Player").transform;

        // Enregistrer la position toutes les 2 secondes
        InvokeRepeating("EnregistrerPosition", 2f, 2f);
    }

    // Appelé depuis ClickInteraction
    public void EnregistrerClic(string nomObjet)
    {
        nombreClics++;
        string ligne = $"CLIC,{Time.time:F2}s,{nomObjet}";
        logs.Add(ligne);
        Debug.Log("Log : " + ligne);
    }

    // Enregistre la position du joueur
    void EnregistrerPosition()
    {
        if (playerTransform != null)
        {
            Vector3 pos = playerTransform.position;
            string ligne = $"POSITION,{Time.time:F2}s,{pos.x:F2},{pos.y:F2},{pos.z:F2}";
            logs.Add(ligne);
        }
    }

    // Quand on quitte le jeu, sauvegarder le fichier
    void OnApplicationQuit()
    {
        float duree = Time.time - tempsDebut;
        logs.Insert(0, $"DUREE_TOTALE,{duree:F2}s");
        logs.Insert(1, $"NOMBRE_CLICS,{nombreClics}");

        string chemin = Application.dataPath + "/donnees_session.csv";
        File.WriteAllLines(chemin, logs);

        Debug.Log("Données sauvegardées dans : " + chemin);
    }
}