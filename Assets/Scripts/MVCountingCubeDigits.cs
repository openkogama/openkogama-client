using System;
using UnityEngine;

public class MVCountingCubeDigits : MonoBehaviour
{
    public MVCountingCubeDigit FrontFirst;
    public MVCountingCubeDigit FrontSecond;
    public MVCountingCubeDigit BackFirst;
    public MVCountingCubeDigit BackSecond;

    public int Number { set { } }

    public MVCountingCubeDigits() { }

    public void AssignNewNumber(int newValue) { }
}
