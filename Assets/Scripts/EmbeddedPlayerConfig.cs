using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

[Serializable]
[CreateAssetMenu]
public class EmbeddedPlayerConfig : ScriptableObject
{
    [SerializeField]
    public List<EmbeddedSiteConfigData> siteData;
    [SerializeField]
    public EmbeddedSiteConfigData kogamaDefaultData;
    [SerializeField]
    public EmbeddedSiteConfigData embeddedDefaultData;
    private bool initialized;
    private EmbeddedSiteConfigData currentSite;

    private class JSONDomainObject
    {
        public string domain;

        [Preserve]
        public JSONDomainObject() { }
    }

    public EmbeddedPlayerConfig() { }

    public void Initialize() { }
    private void OnURLSet(bool ok, string json) { }
    private void InitializeWithURL(string url) { }
    private static bool IsValidHost(string host, string[] hosts) { return default; }
    private static bool DoesHostMatch(string allowedHost, string[] applicationHost) { return default; }
    public EmbeddedSiteConfigData GetCurrentSiteData() { return default; }
    public void ForceEmbedSite(string url) { }
    public bool IsSite(EmbeddedSite embeddedSite) { return default; }
}
