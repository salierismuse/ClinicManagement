using Library.Medical.Models;

namespace Library.Medical.Services
{
    public class AppointmentServiceProxy
    {
        private List<Appointment?> appointments;

        private AppointmentServiceProxy()
        {
            appointments = new List<Appointment?>();
        }

        private static AppointmentServiceProxy? instance;
        private static object instanceLock = new object();

        public static AppointmentServiceProxy Current
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new AppointmentServiceProxy();
                    }
                }
                return instance;
            }
        }

        public List<Appointment?> Appointments
        {
            get
            {
                return appointments;
            }
        }

        public Appointment? AddOrUpdate(Appointment? appointment)
        {
            if (appointment == null || appointment.doc == null)
            {
                return null;
            }

            // conflict: same doctor + same DATE + same HOUR (ignore minutes/seconds), different record
            bool conflict = appointments.Any(a => a != null
                && (a!.Id != appointment.Id)
                && a.doc?.Id == appointment.doc.Id
                && a.Time.Date == appointment.Time.Date
                && a.Time.Hour == appointment.Time.Hour);

            if (conflict)
            {
                return null; // do not add or update
            }

            if (appointment.Id <= 0)
            {
                var maxId = -1;
                if (appointments.Any())
                {
                    maxId = appointments.Select(a => a?.Id ?? -1).Max();
                }
                else
                {
                    maxId = 0;
                }
                appointment.Id = ++maxId;
                appointments.Add(appointment);
            }
            else
            {
                var appointmentToEdit = Appointments.FirstOrDefault(a => (a?.Id ?? 0) == appointment.Id);
                if (appointmentToEdit != null)
                {
                    var index = Appointments.IndexOf(appointmentToEdit);
                    Appointments.RemoveAt(index);
                    appointments.Insert(index, appointment);
                }
            }

            return appointment;
        }

        public Appointment? Delete(int id)
        {
            var appointmentToDelete = appointments
                .Where(a => a != null)
                .FirstOrDefault(a => (a?.Id ?? -1) == id);

            appointments.Remove(appointmentToDelete);
            return appointmentToDelete;
        }
    }
}