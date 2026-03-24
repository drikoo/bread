using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestButton : MonoBehaviour
{
    public void Test()
    {
        Character c =  GameObject.Find("Chips").GetComponent<Character>();
        Character b =  GameObject.Find("Bread").GetComponent<Character>();

        c.executeSkill(b,c.skills[0]);
    }
}