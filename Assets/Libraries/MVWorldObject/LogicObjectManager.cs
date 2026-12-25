using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject;

public class LogicObjectManager
{
    public delegate bool LoopChecker(ref bool loop);
    public delegate bool LinkChecker(ref ReportSeverity severity, ref ValidateLinkStatus status);

    public static LoopChecker LoopCheck;
    public static LinkChecker LinkCheck;

    protected Dictionary<int, IInputSignalReceiver> logicWorldObjects = new Dictionary<int, IInputSignalReceiver>();
    public readonly bool trackLoops;
    public const int updateInterval = 100;
    public const int stepInterval = 1000;
    public const int updatesBeforeStepSend = 10;
    private HashSet<int> updatedIds = new HashSet<int>();

    public int TimeStamp { get; private set; }

    public enum ValidateLinkStatus
    {
        LoopDetected = 0,
        InputObjectIsNull = 1,
        OutputObjectIsNull = 2,
        BothInputAndOutputIsNull = 3,
        LinkAlreadyExists = 4,
        InputObjectDoesNotHaveConnector = 5,
        OutputObjectDoesNotHaveConnector = 6,
        InputObjectIdIsZeroOrLess = 7,
        OutputObjectIdIsZeroOrLess = 8,
        Ok = 9
    }

    public enum ValidateObjectLinkStatus
    {
        ObjectConnectorWOIDIsZeroOrLess = 0,
        ObjectWOIDIsZeroOrLess = 1,
        BothObjectConnectorAndObjectWOIsNull = 2,
        ObjectConnector = 3,
        ObjectWO = 4,
        ObjectConnectorHasNoObjectConnector = 5,
        ObjectConnectorContainsLinkAlready = 6,
        ObjectWOContainsLinkAlready = 7,
        Ok = 8
    }

    public enum ReportSeverity
    {
        Info = 0,
        Warning = 1,
        Error = 2
    }

    public LogicObjectManager(int timeStamp, bool trackLoops)
    {
        this.trackLoops = trackLoops;
        TimeStamp = timeStamp;
    }

    public void Reset()
    {
        TimeStamp = 0;
    }

    public void AddLogicObjectToUpdate(int worldObjectID, IInputSignalReceiver logicWorldObject)
    {
        logicWorldObjects.Add(worldObjectID, logicWorldObject);
    }

    public void RemoveLogicObjectFromUpdate(int worldObjectID)
    {
        if (logicWorldObjects.ContainsKey(worldObjectID))
        {
            logicWorldObjects.Remove(worldObjectID);
        }
    }

    public void Update()
    {
        foreach (IInputSignalReceiver value in logicWorldObjects.Values)
        {
            value.UpdateSignal(value.DefaultInput);
        }
        TimeStamp += 100;
        if (trackLoops)
        {
            ClearDebugIds();
        }
    }

    public static int ResetChunk(int woID, IWorldObjectManager worldObjectManager)
    {
        HashSet<int> hashSet = new HashSet<int>();
        ResetNode(woID, hashSet, worldObjectManager);
        return hashSet.Count;
    }

    public static ValidateObjectLinkStatus ValidateObjectLink(ObjectLink objectLink, IWorldObjectManager worldObjectManager, out ReportSeverity reportSeverity)
    {
        if (objectLink.objectConnectorWOID <= 0)
        {
            reportSeverity = ReportSeverity.Error;
            return ValidateObjectLinkStatus.ObjectConnectorWOIDIsZeroOrLess;
        }
        if (objectLink.objectWOID <= 0)
        {
            reportSeverity = ReportSeverity.Error;
            return ValidateObjectLinkStatus.ObjectWOIDIsZeroOrLess;
        }
        bool flag = worldObjectManager.TryGetWorldObject(objectLink.objectConnectorWOID, out var worldObject);
        bool flag2 = worldObjectManager.TryGetWorldObject(objectLink.objectWOID, out var worldObject2);
        if (!flag && !flag2)
        {
            reportSeverity = ReportSeverity.Info;
            return ValidateObjectLinkStatus.BothObjectConnectorAndObjectWOIsNull;
        }
        if (!flag)
        {
            reportSeverity = ReportSeverity.Info;
            return ValidateObjectLinkStatus.ObjectConnector;
        }
        if (!flag2)
        {
            reportSeverity = ReportSeverity.Info;
            return ValidateObjectLinkStatus.ObjectWO;
        }
        if (!worldObject.HasObjectConnector)
        {
            reportSeverity = ReportSeverity.Error;
            return ValidateObjectLinkStatus.ObjectConnectorHasNoObjectConnector;
        }
        if (worldObject.ContainObjectLink(objectLink))
        {
            reportSeverity = ReportSeverity.Info;
            return ValidateObjectLinkStatus.ObjectConnectorContainsLinkAlready;
        }
        if (worldObject2.ContainObjectLink(objectLink))
        {
            reportSeverity = ReportSeverity.Info;
            return ValidateObjectLinkStatus.ObjectWOContainsLinkAlready;
        }
        reportSeverity = ReportSeverity.Info;
        return ValidateObjectLinkStatus.Ok;
    }

    public static ValidateLinkStatus ValidateLink(int linkOutputWoId, int linkInputWoId, IWorldObjectManager worldObjectManager, bool validateLoops, out ReportSeverity reportSeverity)
    {
        reportSeverity = default;
        ValidateLinkStatus answer = default;
        if (LinkCheck != null && LinkCheck(ref reportSeverity, ref answer))
        {
            return answer;
        }
        if (linkInputWoId <= 0)
        {
            reportSeverity = ReportSeverity.Error;
            return ValidateLinkStatus.InputObjectIdIsZeroOrLess;
        }
        if (linkOutputWoId <= 0)
        {
            reportSeverity = ReportSeverity.Error;
            return ValidateLinkStatus.OutputObjectIdIsZeroOrLess;
        }
        bool flag = worldObjectManager.TryGetWorldObject(linkOutputWoId, out var worldObject);
        bool flag2 = worldObjectManager.TryGetWorldObject(linkInputWoId, out var worldObject2);
        if (!flag && !flag2)
        {
            reportSeverity = ReportSeverity.Info;
            return ValidateLinkStatus.BothInputAndOutputIsNull;
        }
        if (!flag)
        {
            reportSeverity = ReportSeverity.Info;
            return ValidateLinkStatus.OutputObjectIsNull;
        }
        if (!flag2)
        {
            reportSeverity = ReportSeverity.Info;
            return ValidateLinkStatus.InputObjectIsNull;
        }
        if (!worldObject2.HasInputConnector)
        {
            reportSeverity = ReportSeverity.Error;
            return ValidateLinkStatus.InputObjectDoesNotHaveConnector;
        }
        if (!worldObject.HasOutputConnector)
        {
            reportSeverity = ReportSeverity.Error;
            return ValidateLinkStatus.OutputObjectDoesNotHaveConnector;
        }
        if (DoesLinkExist(worldObject, linkInputWoId))
        {
            reportSeverity = ReportSeverity.Info;
            return ValidateLinkStatus.LinkAlreadyExists;
        }
        bool loopDetected = false;
        if (validateLoops)
        {
            ValidateLink(linkOutputWoId, linkInputWoId, worldObjectManager, ref loopDetected);
            if (loopDetected)
            {
                reportSeverity = ReportSeverity.Error;
                return ValidateLinkStatus.LoopDetected;
            }
        }
        reportSeverity = ReportSeverity.Info;
        return ValidateLinkStatus.Ok;
    }

    private static bool DoesLinkExist(MVWorldObject outputWo, int inputWOID)
    {
        foreach (Link outputLinkRef in outputWo.OutputLinkRefs)
        {
            if (outputLinkRef.inputWOID == inputWOID)
            {
                return true;
            }
        }
        return false;
    }

    private static void ValidateLink(int woIdFrom, int woIdTo, IWorldObjectManager worldObjectManager, ref bool loopDetected)
    {
        if (LoopCheck != null && LoopCheck(ref loopDetected))
        {
            return;
        }
        if (woIdFrom == woIdTo)
        {
            loopDetected = true;
            return;
        }
        MVWorldObject worldObject = worldObjectManager.GetWorldObject(woIdTo);
        foreach (Link outputLinkRef in worldObject.OutputLinkRefs)
        {
            ValidateLink(woIdFrom, outputLinkRef.inputWOID, worldObjectManager, ref loopDetected);
            if (loopDetected)
            {
                break;
            }
        }
    }

    private static void ResetNode(int woID, HashSet<int> resetNodes, IWorldObjectManager worldObjectManager)
    {
        if (resetNodes.Contains(woID))
        {
            return;
        }
        MVWorldObject worldObject = worldObjectManager.GetWorldObject(woID);
        ((ILogicWorldObject)worldObject).InputSignalReceiver.Reset();
        worldObject.Reset();
        resetNodes.Add(woID);
        foreach (Link inputLinkRef in worldObject.InputLinkRefs)
        {
            ResetNode(inputLinkRef.outputWOID, resetNodes, worldObjectManager);
        }
        foreach (Link outputLinkRef in worldObject.OutputLinkRefs)
        {
            ResetNode(outputLinkRef.inputWOID, resetNodes, worldObjectManager);
        }
    }

    public void DebugAddId(int id)
    {
        if (updatedIds.Contains(id))
        {
            throw new Exception("Id already evaluated. This is a loop issue");
        }
        updatedIds.Add(id);
    }

    private void ClearDebugIds()
    {
        updatedIds.Clear();
    }

    public override string ToString()
    {
        return $"logicWorldObjects.Count {logicWorldObjects.Values.Count} ";
    }
}
