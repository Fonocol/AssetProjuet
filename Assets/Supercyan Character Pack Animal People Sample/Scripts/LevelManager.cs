using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private List<Level> levels = new List<Level>();
    [SerializeField] private Transform levelParent;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Counter counter;

    public void SetLevel(Level level)
    {
        DestroyLevels();
        Instantiate(level.LevelPrefab, levelParent);

        // Désactive temporairement le CharacterController pour téléporter le joueur proprement
        CharacterController cc = playerTransform.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        playerTransform.position = level.StartPosition;
        if (cc != null) cc.enabled = true;

        if (counter != null) counter.SetCounter(level.CoinNumber);
    }

    public void DestroyLevels()
    {
        for (int i = levelParent.childCount - 1; i >= 0; i--)
        {
            Destroy(levelParent.GetChild(i).gameObject);
        }
    }
}