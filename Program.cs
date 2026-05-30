using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaCitasMedicas
{
    public interface IRecordatorio
    {
        void Enviar(string mensaje);
    }

    public class RecordatorioCorreo : IRecordatorio
    {
        public void Enviar(string mensaje)
        {
            Console.WriteLine($"[Recordatorio] {mensaje}");
        }
    }

    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;

        public Paciente(int id, string nombre, string telefono, string correo)
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
            Correo = correo;
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"ID: {Id} | Nombre: {Nombre} | Teléfono: {Telefono}");
        }
    }

    public class Especialidad
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;

        public Especialidad(int id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }
    }

    public class Medico
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public Especialidad Especialidad { get; set; } = default!;

        public Medico(int id, string nombre, Especialidad especialidad)
        {
            Id = id;
            Nombre = nombre;
            Especialidad = especialidad;
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"ID: {Id} | Médico: {Nombre} | Especialidad: {Especialidad.Nombre}");
        }
    }

    public class Cita
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = string.Empty;

        public Paciente Paciente { get; set; } = default!;
        public Medico Medico { get; set; } = default!;

        public Cita(int id, DateTime fecha, Paciente paciente, Medico medico)
        {
            Id = id;
            Fecha = fecha;
            Paciente = paciente;
            Medico = medico;
            Estado = "Agendada";
        }

        public void Cancelar()
        {
            Estado = "Cancelada";
        }

        public void Reprogramar(DateTime nuevaFecha)
        {
            Fecha = nuevaFecha;
        }

        public void Mostrar()
        {
            Console.WriteLine(
                $"Cita #{Id} | Paciente: {Paciente.Nombre} | Médico: {Medico.Nombre} | Fecha: {Fecha} | Estado: {Estado}");
        }
    }

    public class ClinicaRepository
    {
        public List<Paciente> Pacientes = new();
        public List<Medico> Medicos = new();
        public List<Especialidad> Especialidades = new();
        public List<Cita> Citas = new();
    }

    public class ConsoleUI
    {
        private readonly ClinicaRepository repo = new();
        private readonly IRecordatorio recordatorio = new RecordatorioCorreo();

        public void Run()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("=== SISTEMA DE CITAS MEDICAS ===");
                Console.WriteLine("1. Registrar paciente");
                Console.WriteLine("2. Registrar especialidad");
                Console.WriteLine("3. Registrar médico");
                Console.WriteLine("4. Agendar cita");
                Console.WriteLine("5. Ver pacientes");
                Console.WriteLine("6. Ver médicos");
                Console.WriteLine("7. Ver citas");
                Console.WriteLine("8. Cancelar cita");
                Console.WriteLine("9. Reprogramar cita");
                Console.WriteLine("10. Enviar recordatorio");
                Console.WriteLine("11. Salir");
                Console.Write("Opción: ");

                string opcion = Console.ReadLine() ?? string.Empty;

                switch (opcion)
                {
                    case "1": RegistrarPaciente(); break;
                    case "2": RegistrarEspecialidad(); break;
                    case "3": RegistrarMedico(); break;
                    case "4": AgendarCita(); break;
                    case "5": VerPacientes(); break;
                    case "6": VerMedicos(); break;
                    case "7": VerCitas(); break;
                    case "8": CancelarCita(); break;
                    case "9": ReprogramarCita(); break;
                    case "10": EnviarRecordatorio(); break;
                    case "11": return;
                    default: Console.WriteLine("Opción inválida."); break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }
        }

        private bool LeerEntero(string prompt, out int valor)
        {
            Console.Write(prompt);
            string entrada = Console.ReadLine() ?? string.Empty;
            if (!int.TryParse(entrada, out valor))
            {
                Console.WriteLine("ID inválido.");
                return false;
            }
            return true;
        }

        private bool LeerFecha(string prompt, out DateTime fecha)
        {
            Console.Write(prompt);
            string entrada = Console.ReadLine() ?? string.Empty;
            if (!DateTime.TryParse(entrada, out fecha))
            {
                Console.WriteLine("Fecha inválida.");
                return false;
            }
            return true;
        }

        private void RegistrarPaciente()
        {
            if (!LeerEntero("ID: ", out int id))
            {
                return;
            }

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? string.Empty;

            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine() ?? string.Empty;

            Console.Write("Correo: ");
            string correo = Console.ReadLine() ?? string.Empty;

            repo.Pacientes.Add(new Paciente(id, nombre, telefono, correo));
            Console.WriteLine("Paciente registrado.");
        }

        private void RegistrarEspecialidad()
        {
            if (!LeerEntero("ID: ", out int id))
            {
                return;
            }

            Console.Write("Nombre especialidad: ");
            string nombre = Console.ReadLine() ?? string.Empty;

            repo.Especialidades.Add(new Especialidad(id, nombre));
            Console.WriteLine("Especialidad registrada.");
        }

        private void RegistrarMedico()
        {
            if (!repo.Especialidades.Any())
            {
                Console.WriteLine("Debe registrar una especialidad primero.");
                return;
            }

            if (!LeerEntero("ID: ", out int id))
            {
                return;
            }

            Console.Write("Nombre médico: ");
            string nombre = Console.ReadLine() ?? string.Empty;

            Console.WriteLine("Especialidades:");
            foreach (var e in repo.Especialidades)
            {
                Console.WriteLine($"{e.Id} - {e.Nombre}");
            }

            if (!LeerEntero("Seleccione ID especialidad: ", out int idEsp))
            {
                return;
            }

            var especialidad = repo.Especialidades.FirstOrDefault(x => x.Id == idEsp);
            if (especialidad == null)
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            repo.Medicos.Add(new Medico(id, nombre, especialidad));
            Console.WriteLine("Médico registrado.");
        }

        private void AgendarCita()
        {
            if (!repo.Pacientes.Any() || !repo.Medicos.Any())
            {
                Console.WriteLine("Debe registrar pacientes y médicos.");
                return;
            }

            if (!LeerEntero("ID cita: ", out int id))
            {
                return;
            }

            Console.WriteLine("Pacientes:");
            foreach (var p in repo.Pacientes)
            {
                Console.WriteLine($"{p.Id} - {p.Nombre}");
            }

            if (!LeerEntero("ID paciente: ", out int idPaciente))
            {
                return;
            }

            Console.WriteLine("Médicos:");
            foreach (var m in repo.Medicos)
            {
                Console.WriteLine($"{m.Id} - {m.Nombre}");
            }

            if (!LeerEntero("ID médico: ", out int idMedico))
            {
                return;
            }

            if (!LeerFecha("Fecha (yyyy-mm-dd): ", out DateTime fecha))
            {
                return;
            }

            var paciente = repo.Pacientes.FirstOrDefault(x => x.Id == idPaciente);
            if (paciente == null)
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var medico = repo.Medicos.FirstOrDefault(x => x.Id == idMedico);
            if (medico == null)
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            repo.Citas.Add(new Cita(id, fecha, paciente, medico));
            Console.WriteLine("Cita agendada.");
        }

        private void VerPacientes()
        {
            foreach (var p in repo.Pacientes)
            {
                p.MostrarDatos();
            }
        }

        private void VerMedicos()
        {
            foreach (var m in repo.Medicos)
            {
                m.MostrarDatos();
            }
        }

        private void VerCitas()
        {
            foreach (var c in repo.Citas)
            {
                c.Mostrar();
            }
        }

        private void CancelarCita()
        {
            if (!LeerEntero("ID cita: ", out int id))
            {
                return;
            }

            var cita = repo.Citas.FirstOrDefault(x => x.Id == id);
            if (cita == null)
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            cita.Cancelar();
            Console.WriteLine("Cita cancelada.");
        }

        private void ReprogramarCita()
        {
            if (!LeerEntero("ID cita: ", out int id))
            {
                return;
            }

            var cita = repo.Citas.FirstOrDefault(x => x.Id == id);
            if (cita == null)
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            if (!LeerFecha("Nueva fecha (yyyy-mm-dd): ", out DateTime fecha))
            {
                return;
            }

            cita.Reprogramar(fecha);
            Console.WriteLine("Cita reprogramada.");
        }

        private void EnviarRecordatorio()
        {
            Console.Write("Mensaje: ");
            string mensaje = Console.ReadLine() ?? string.Empty;
            recordatorio.Enviar(mensaje);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Title = "Sistema de Citas Médicas";

            ConsoleUI ui = new ConsoleUI();
            ui.Run();
        }
    }
}