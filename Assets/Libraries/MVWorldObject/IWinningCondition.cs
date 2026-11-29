using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public interface IWinningCondition
{
    IWinningCondition Parent { get; }
    bool Forfilled { get; }
    bool IsSingleton { get; }

    event EventHandler<EventArgs> OnWinningConditionChanged;

    bool Traverse(Func<IWinningCondition, bool> callBack);
    void Reset();
}
