using UnityEngine;

[CreateAssetMenu(fileName = "SpikePattern", menuName = "Scriptable Objects/SpikePattern")]
public class SpikePattern : ScriptableObject
{
    public int[] activeIndices;
}
