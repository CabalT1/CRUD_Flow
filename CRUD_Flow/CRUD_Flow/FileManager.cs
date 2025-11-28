using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CRUD_Flow
{
    public static class FileManager
    {
        private static readonly string dir = "data";
        private static readonly string filePath = Path.Combine(dir, "notes.json");

        public static List<Note> LoadNotes()
        {
            Directory.CreateDirectory(dir);

            if (!File.Exists(filePath))
                return new List<Note>();

            try
            {
                string json = File.ReadAllText(filePath);
                var notes = JsonSerializer.Deserialize<List<Note>>(json);
                return notes ?? new List<Note>();
            }
            catch
            {
                return new List<Note>();
            }
        }

        public static void SaveNotes(List<Note> notes)
        {
            Directory.CreateDirectory(dir);
            string json = JsonSerializer.Serialize(notes, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
    }
}