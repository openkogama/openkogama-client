#if UNITY_WEBGL && !UNITY_EDITOR
using System.Collections;
using System.Runtime.InteropServices;
using ExitGames.Client.Photon;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class BrowserSocket : IPhotonSocket
{
    private const string PhotonProtocol = "GpBinaryV16";
    private const int Connecting = 0;
    private const int Open = 1;
    private const int Failed = 3;
    private int id;
    private GameObject host;

    private class Pump : MonoBehaviour
    {
    }

    [DllImport("__Internal")]
    private static extern int BrowserSocketOpen(string url, string protocol);
    [DllImport("__Internal")]
    private static extern int BrowserSocketState(int id);
    [DllImport("__Internal")]
    private static extern int BrowserSocketSend(int id, byte[] data, int length);
    [DllImport("__Internal")]
    private static extern int BrowserSocketPeek(int id);
    [DllImport("__Internal")]
    private static extern int BrowserSocketRead(int id, byte[] data, int length);
    [DllImport("__Internal")]
    private static extern void BrowserSocketClose(int id);

    [Preserve]
    public BrowserSocket(PeerBase peerBase) : base(peerBase)
    {
        PollReceive = false;
    }

    public override bool Connect()
    {
        if (!base.Connect())
        {
            return false;
        }
        State = PhotonSocketState.Connecting;
        id = BrowserSocketOpen(ConnectAddress, PhotonProtocol);
        host = new GameObject("BrowserSocket");
        Object.DontDestroyOnLoad(host);
        host.AddComponent<Pump>().StartCoroutine(Run());
        return true;
    }

    public override bool Disconnect()
    {
        State = PhotonSocketState.Disconnecting;
        if (id != 0)
        {
            BrowserSocketClose(id);
            id = 0;
        }
        if (host != null)
        {
            Object.Destroy(host);
            host = null;
        }
        State = PhotonSocketState.Disconnected;
        return true;
    }

    public override PhotonSocketError Send(byte[] data, int length)
    {
        if (State != PhotonSocketState.Connected)
        {
            return PhotonSocketError.Skipped;
        }
        return BrowserSocketSend(id, data, length) == 1 ? PhotonSocketError.Success : PhotonSocketError.Exception;
    }

    public override PhotonSocketError Receive(out byte[] data)
    {
        data = null;
        return PhotonSocketError.NoData;
    }

    private IEnumerator Run()
    {
        while (id != 0 && BrowserSocketState(id) == Connecting)
        {
            yield return null;
        }
        if (id == 0)
        {
            yield break;
        }
        if (BrowserSocketState(id) != Open)
        {
            HandleException(StatusCode.ExceptionOnConnect);
            yield break;
        }
        State = PhotonSocketState.Connected;
        peerBase.OnConnect();
        while (id != 0)
        {
            int length;
            while (id != 0 && (length = BrowserSocketPeek(id)) >= 0)
            {
                byte[] message = new byte[Mathf.Max(length, 3)];
                BrowserSocketRead(id, message, length);
                if (length > 0)
                {
                    HandleReceivedDatagram(message, length, willBeReused: false);
                }
            }
            if (id == 0)
            {
                yield break;
            }
            int state = BrowserSocketState(id);
            if (state != Open)
            {
                HandleException(state == Failed ? StatusCode.ExceptionOnReceive : StatusCode.DisconnectByServerReasonUnknown);
                yield break;
            }
            yield return null;
        }
    }
}
#endif
