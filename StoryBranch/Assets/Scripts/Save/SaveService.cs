using System;
using System.IO;
using UnityEngine;

namespace StoryBranch
{
    /// <summary>Almacenamiento intercambiable: JSON ahora; SQLite podría entrar detrás de esta interfaz.</summary>
    public interface ISaveStore
    {
        bool Exists { get; }
        string Read();
        /// <summary>Copia anterior al último guardado, o null si no existe.</summary>
        string ReadBackup();
        void Write(string payload);
        void Delete();
    }

    /// <summary>Escritura atómica: se escribe un temporal y se reemplaza el archivo, conservando un .bak.</summary>
    public class JsonFileSaveStore : ISaveStore
    {
        readonly string path;
        string BackupPath => path + ".bak";
        string TempPath => path + ".tmp";

        public JsonFileSaveStore(string path) => this.path = path;

        public static JsonFileSaveStore Default() =>
            new(Path.Combine(Application.persistentDataPath, "storybranch_save.json"));

        public bool Exists => File.Exists(path) || File.Exists(BackupPath);

        public string Read() => File.Exists(path) ? File.ReadAllText(path) : null;

        public string ReadBackup() => File.Exists(BackupPath) ? File.ReadAllText(BackupPath) : null;

        public void Write(string payload)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(TempPath, payload);
            if (File.Exists(path))
            {
                File.Copy(path, BackupPath, true);
                File.Delete(path);
            }
            File.Move(TempPath, path);
        }

        public void Delete()
        {
            foreach (var p in new[] { path, BackupPath, TempPath })
                if (File.Exists(p)) File.Delete(p);
        }
    }

    /// <summary>Guardado y carga versionados (R15). Un guardado dañado se recupera desde la copia de respaldo.</summary>
    public class SaveService
    {
        readonly ISaveStore store;

        public SaveService(ISaveStore store) => this.store = store ?? throw new ArgumentNullException(nameof(store));

        public SaveData Load()
        {
            if (!store.Exists) return new SaveData();
            if (TryParse(SafeRead(store.Read), out var data)) return Migrate(data);
            Debug.LogWarning("[StoryBranch] Main save unreadable; trying backup.");
            if (TryParse(SafeRead(store.ReadBackup), out data)) return Migrate(data);
            Debug.LogError("[StoryBranch] Save and backup unreadable; starting fresh.");
            return new SaveData();
        }

        public void Save(SaveData data)
        {
            data.version = SaveData.CurrentVersion;
            store.Write(JsonUtility.ToJson(data, true));
        }

        public void DeleteAll() => store.Delete();

        static string SafeRead(Func<string> read)
        {
            try { return read(); }
            catch (Exception ex)
            {
                Debug.LogWarning($"[StoryBranch] Could not read save: {ex.Message}");
                return null;
            }
        }

        static bool TryParse(string json, out SaveData data)
        {
            data = null;
            if (string.IsNullOrWhiteSpace(json)) return false;
            try
            {
                data = JsonUtility.FromJson<SaveData>(json);
                return data != null && data.version > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>Cada cambio de formato sube <see cref="SaveData.CurrentVersion"/> y añade un paso aquí.</summary>
        public static SaveData Migrate(SaveData data)
        {
            if (data.version > SaveData.CurrentVersion)
                Debug.LogWarning($"[StoryBranch] Save comes from a newer version ({data.version}).");
            // if (data.version < 2) { ...convertir v1 → v2...; data.version = 2; }
            data.current ??= new SessionState();
            data.mastery ??= new MasteryData();
            data.options ??= new OptionsData();
            data.version = SaveData.CurrentVersion;
            return data;
        }
    }
}
