using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StringIntDictionary", menuName = "DataTypes/StringIntDictionary")]

public class StringIntDictionary : ScriptableObject
{
    
    [SerializeField] public Dictionary<string, int> dictionary = new Dictionary<string, int>();

}
