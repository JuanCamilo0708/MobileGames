using UnityEngine;

public class SpikesManager : MonoBehaviour
{
    [SerializeField] private Spike[] leftSpikes;
    [SerializeField] private Spike[] rightSpikes;

    [SerializeField] private SpikePattern[] patterns;

    public void ResetSpikes()
    {
        Clear(leftSpikes);
        Clear(rightSpikes);
        GenerateRight();
    }
    public void GenerateLeft()
    {
        Clear(rightSpikes);
        ApplyPattern(leftSpikes);
    }

    public void GenerateRight()
    {
        Clear(leftSpikes);
        ApplyPattern(rightSpikes);
    }

    private void Clear(Spike[] spikes)
    {
        foreach (var spike in spikes)
        {
            spike.gameObject.SetActive(false);
        }
    }
    private void ApplyPattern(Spike[] spikes)
    {
        Clear(spikes);

        SpikePattern pattern =
            patterns[Random.Range(0, patterns.Length)];

        foreach (int index in pattern.activeIndices)
        {
            if (index >= 0 && index < spikes.Length)
            {
                spikes[index].gameObject.SetActive(true);
            }
        }
    }
}
