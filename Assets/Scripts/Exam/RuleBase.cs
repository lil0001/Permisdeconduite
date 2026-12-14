using System;
using UnityEngine;

public abstract class RuleBase : MonoBehaviour, IRule
{
    public CarState car;

    public abstract string RuleName { get; }
    public event Action<Fault> FaultRaised;

    public abstract void Check();
    public virtual void ResetRule() { }

    protected void Raise(FaultSeverity severity, string description)
    {
        FaultRaised?.Invoke(new Fault(RuleName, severity, description));
    }
}