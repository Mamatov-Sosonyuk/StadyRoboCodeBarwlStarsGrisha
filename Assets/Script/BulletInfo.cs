using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Bullet/Add bulet type")]

public class BulletInfo : ScriptableObject
{
    public GameObject render;
    public int damage;
    public float speed;
}
