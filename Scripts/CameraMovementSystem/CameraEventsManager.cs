using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CameraEventsManager : MonoBehaviour
{
    public enum EVENT_TYPE { ClassicChessDoorOpen, FadeAllEnvironmentBeforeRoomScene }

    public abstract void ProcessEventFunction(EVENT_TYPE type);
}
