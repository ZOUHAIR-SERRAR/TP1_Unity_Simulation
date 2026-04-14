using UnityEngine;

public class ClickInteraction : MonoBehaviour
{
    private Camera playerCamera;

    void Start()
    {
        playerCamera = Camera.main;
    }

    void Update()
    {
        // Quand l'utilisateur clique (bouton gauche)
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 10f))
            {
                GameObject objetClique = hit.collider.gameObject;

                // Changer la couleur de l'objet
                Renderer rend = objetClique.GetComponent<Renderer>();
                if (rend != null)
                {
                    rend.material.color = new Color(Random.value, Random.value, Random.value);
                }

                // Afficher un message dans la console
                Debug.Log("Objet cliqué : " + objetClique.name + " à " + Time.time + "s");

                // Envoyer l'info au DataLogger
                DataLogger.Instance.EnregistrerClic(objetClique.name);
            }
        }
    }
}