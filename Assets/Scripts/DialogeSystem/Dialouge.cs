using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;



[System.Serializable]
public class Dialouge //I spelt wrong
{
    [SerializeField] List<Line> lines;
    

    public List<Line> Lines
    {
        get { return lines; }
    }

}
