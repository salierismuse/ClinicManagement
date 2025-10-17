using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Medical.Models;

namespace Library.Medical.Services
{
    public class MedicalNotesServiceProxy
    {
        private List<MedicalNotes?> medicalNotes;

        private MedicalNotesServiceProxy()
        {
            medicalNotes = new List<MedicalNotes?>();
        }

        private static MedicalNotesServiceProxy? instance;
        private static object instanceLock = new object();

        public static MedicalNotesServiceProxy Current
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new MedicalNotesServiceProxy();
                    }
                }
                return instance;
            }
        }

        public List<MedicalNotes?> MedicalNotesList
        {
            get
            {
                return medicalNotes;
            }
        }

        public MedicalNotes? AddOrUpdate(MedicalNotes? notes)
        {
            if (notes == null)
            {
                return null;
            }

            if (notes.Id <= 0)
            {
                var maxId = -1;
                if (medicalNotes.Any())
                {
                    maxId = medicalNotes.Select(m => m?.Id ?? -1).Max();
                }
                else
                {
                    maxId = 0;
                }
                notes.Id = ++maxId;
                medicalNotes.Add(notes);
            }
            else
            {
                var notesToEdit = MedicalNotesList.FirstOrDefault(m => (m?.Id ?? 0) == notes.Id);
                if (notesToEdit != null)
                {
                    var index = MedicalNotesList.IndexOf(notesToEdit);
                    MedicalNotesList.RemoveAt(index);
                    medicalNotes.Insert(index, notes);
                }
            }

            return notes;
        }

        public MedicalNotes? Delete(int id)
        {
            var notesToDelete = medicalNotes
                .Where(m => m != null)
                .FirstOrDefault(m => (m?.Id ?? -1) == id);

            medicalNotes.Remove(notesToDelete);
            return notesToDelete;
        }
    }
}