using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public class TeamEventArgs : EventArgs
    {
        public MVTeam team;

        public TeamEventArgs(MVTeam team)
        {
            this.team = team;
        }
    }
}
