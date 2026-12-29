using LethalInternship.SharedAbstractions.Enums;
using UnityEngine;

namespace LethalInternship.SharedAbstractions.Interns
{
    public interface IInterestPoint
    {
        Transform? Transform { get; }
        Vector3 Point { get; }
        Vector3? Offset { get; }
        EnumCommandTypes? CommandType { get; }
        bool IsInvalid { get; }

        bool IsCompatibleWith(IInterestPoint other);
    }
}
