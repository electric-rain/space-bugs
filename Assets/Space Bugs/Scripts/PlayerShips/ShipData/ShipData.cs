using UnityEngine;

[CreateAssetMenu(fileName = "ShipData", menuName = "SpaceBugs/ShipData")]
public class ShipData : ScriptableObject
{
    public string ShipName;
    public GameObject ShipPrefab;

    public float Acceletation;

    public float MaxSpeed;
    public float Drag;
}
