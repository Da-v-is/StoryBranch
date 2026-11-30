using System;
using System.Collections.Generic;
using UnityEngine;

namespace StoryBranch
{
    /// <summary>Variables narrativas con topes (doc 03, regla «Topes y mínimos»).
    /// Las variables no declaradas se tratan como banderas libres sin tope.</summary>
    public class VariableStore
    {
        readonly Dictionary<string, VariableDef> defs = new();
        readonly Dictionary<string, float> values = new();

        public event Action<string, float, float> Changed; // nombre, antes, después

        public void Reset(IEnumerable<VariableDef> definitions)
        {
            defs.Clear();
            values.Clear();
            foreach (var d in definitions)
            {
                defs[d.name] = d;
                values[d.name] = Clamp(d, d.initial);
            }
        }

        public float Get(string name) => values.TryGetValue(name, out var v) ? v : 0f;

        public bool IsDeclared(string name) => defs.ContainsKey(name);

        public VariableDef GetDef(string name) => defs.TryGetValue(name, out var d) ? d : null;

        public IEnumerable<VariableDef> Definitions => defs.Values;

        public void Apply(Effect effect)
        {
            if (effect == null || string.IsNullOrEmpty(effect.variable)) return;
            if (effect.conditions != null && effect.conditions.Count > 0 && !ConditionEvaluator.All(effect.conditions, this)) return;
            float before = Get(effect.variable);
            float target = effect.set ? effect.value : before + effect.delta;
            Set(effect.variable, target, before);
        }

        public void Set(string name, float value) => Set(name, value, Get(name));

        void Set(string name, float value, float before)
        {
            float after = defs.TryGetValue(name, out var d) ? Clamp(d, value) : value;
            values[name] = after;
            if (!Mathf.Approximately(before, after)) Changed?.Invoke(name, before, after);
        }

        static float Clamp(VariableDef d, float v)
        {
            v = Mathf.Clamp(v, d.min, d.max);
            float factor = Mathf.Pow(10, d.decimals);
            return Mathf.Round(v * factor) / factor;
        }

        public List<VarEntry> Snapshot()
        {
            var list = new List<VarEntry>();
            foreach (var kv in values) list.Add(new VarEntry { name = kv.Key, value = kv.Value });
            return list;
        }

        public void Restore(List<VarEntry> snapshot)
        {
            foreach (var e in snapshot) values[e.name] = e.value;
        }
    }

    [Serializable]
    public class VarEntry
    {
        public string name;
        public float value;
    }
}
