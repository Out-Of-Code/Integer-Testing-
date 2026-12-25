using UnityEngine;

[CreateAssetMenu(fileName = "New Program", menuName = "Integer/Inventory/Program")]
public class ProgramDefinition : ScriptableObject
{
    [Header("Identity")]
    public string programName = "NEW.EXE";
    [TextArea] public string description;

    [Min(1)]
    [Tooltip("Wristband storage required to install this program.")]
    public int storageCost = 1;
}
