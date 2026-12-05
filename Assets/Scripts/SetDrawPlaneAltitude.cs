using System;
using UnityEngine;

public class SetDrawPlaneAltitude : MonoBehaviour
{
    public SetDrawPlaneAltitude() { }

    public void Up()
    {
        DrawPlane.MoveDrawPlane(1);
    }

    public void Down()
    {
        DrawPlane.MoveDrawPlane(-1);
    }
}
