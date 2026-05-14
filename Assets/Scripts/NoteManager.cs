using UnityEngine;
using UnityEngine.SceneManagement;

public class NoteManager : MonoBehaviour
{
    public GameObject[] notes;

    int currentIndex = 0;

    void Start()
    {
        for (int i = 0; i < notes.Length; i++)
            notes[i].SetActive(i == 0);
    }

    public void ActivateNextNote()
    {
        if (currentIndex < notes.Length)
            notes[currentIndex].SetActive(false);

        currentIndex++;

        if (currentIndex < notes.Length)
        {
            notes[currentIndex].SetActive(true);
        }
        else
        {
            SceneManager.LoadScene("EndScene");
        }
    }

    public Transform CurrentNoteTarget()
    {
        if (currentIndex < notes.Length)
            return notes[currentIndex].transform;

        return null;
    }
}
