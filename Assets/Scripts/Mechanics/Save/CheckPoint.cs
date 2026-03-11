using UnityEditor;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] private SaveManager saveManager;

    private SpriteRenderer sRend;

    private void Awake()
    {
        sRend = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            sRend.color = Color.green;

            saveManager.SaveGame(other.transform.position);

            Debug.Log("CheckPoint hit");
        }
    }
}
