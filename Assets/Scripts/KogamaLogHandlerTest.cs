using System;
using UnityEngine;

public class KogamaLogHandlerTest : MonoBehaviour
{
    private ProxyLogHandler kogamaLogHandler;
    [SerializeField]
    private string s;
    [SerializeField]
    private LogType logType;

    public KogamaLogHandlerTest() { }

    private void Start() { }
    private void KogamaLogHandlerOnOnLogReceived(object sender, ProxyLogHandler.LogFormatData e) { }
    private void Update() { }
}
