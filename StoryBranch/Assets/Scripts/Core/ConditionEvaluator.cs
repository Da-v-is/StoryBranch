using System.Collections.Generic;
using UnityEngine;

namespace StoryBranch
{
    public static class ConditionEvaluator
    {
        const float Epsilon = 0.0001f;

        public static bool All(IEnumerable<Condition> conditions, VariableStore vars)
        {
            if (conditions == null) return true;
            foreach (var c in conditions)
                if (!Evaluate(c, vars)) return false;
            return true;
        }

        public static bool Evaluate(Condition c, VariableStore vars)
        {
            float v = vars.Get(c.variable);
            switch (c.op)
            {
                case ">=": return v >= c.value - Epsilon;
                case "<=": return v <= c.value + Epsilon;
                case ">": return v > c.value + Epsilon;
                case "<": return v < c.value - Epsilon;
                case "==": return Mathf.Abs(v - c.value) <= Epsilon;
                case "!=": return Mathf.Abs(v - c.value) > Epsilon;
                default:
                    Debug.LogWarning($"Operador desconocido «{c.op}» en condición sobre {c.variable}");
                    return false;
            }
        }

        public static bool IsKnownOperator(string op) =>
            op is ">=" or "<=" or ">" or "<" or "==" or "!=";
    }
}
