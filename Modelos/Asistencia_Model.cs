namespace AsistenciaEmpleados.Modelos
{
    public class Asistencia_Model
    {
        public int IdAsistencia { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }
    }
}
