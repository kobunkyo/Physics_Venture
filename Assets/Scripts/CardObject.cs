using UnityEngine;

[CreateAssetMenu(fileName = "CardObject", menuName = "Scriptable Objects/CardObject")]

public class CardObject : ScriptableObject
{
    public enum ObjectPosition
    {
        CartPosition,
        PusherPosition,
        FloorPosition
    }
    public string itemName;
    public Sprite artwork;
    public float force;
    public float mass;
    public ObjectPosition objectPosition;
}
