using UnityEngine;
[CreateAssetMenu(fileName = "Level",menuName = "ScriptableObject/Level",order =0)]
public class Level : ScriptableObject
{
    public int CoinNumber;
    public Vector3 StartPosition;
    public GameObject LevelPrefab;
}
