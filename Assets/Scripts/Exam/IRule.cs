using System;

public interface IRule
{
    string RuleName { get; }
    event Action<Fault> FaultRaised;
    void Check();        // appelée à chaque frame par l'Examiner
    void ResetRule();    // appelée au début de l'examen
}